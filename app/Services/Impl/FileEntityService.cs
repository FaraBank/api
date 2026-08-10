using Amazon.S3;
using Amazon.S3.Model;
using NHibernate.Linq;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.FileVersion;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FileEntityService(StorageConfig stortageConfig, IAmazonS3 s3, IFilePatternEntityContract patternProvider, ILoggedInUserContract loggedInUserProvider, NHibernate.ISession session, IClockContract clock) : ModelServiceBase<FileEntity>(session), IFileEntityContract
{
	async Task<FileEntity> IFileEntityContract.UploadAsync(
		Guid? ownerGlobalId,
		Guid? globalId,
		string patternKey,
		Guid entityGlobalId,
		IFormFile file,
		Func<Guid?, Guid?, Guid, FilePatternEntity, Task<FileEntity?>> currentFileLoader,
		CancellationToken cancellationToken
	) {
		var pattern = await patternProvider.GetByKeyAsync(patternKey, cancellationToken) ?? throw new StaticEntityNotFoundException<FilePatternEntity>(x => x.Key, patternKey);

		if (file.Length <= 0) {
			throw new EmptyFileUploadedException();
		}

		if (pattern.MaxLength < file.Length) {
			throw new BigFileUploadedException(file.Length, pattern.MaxLength);
		}

		string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
		if (extension.IsUseless()) {
			throw new ExtensionlessFileUploadException("File has not extension.");
		}

		if (!pattern.Extensions.ToLowerInvariant().Split("|").Contains(extension.Trim('.'))) {
			throw new UnsupportedFileException(extension, pattern.Extensions);
		}

		var entity = await session.CreateCriteria(pattern.EntityType).Add(NHibernate.Criterion.Restrictions.Eq(nameof(EntityBase.GlobalID), entityGlobalId)).UniqueResultAsync(cancellationToken)
		?? throw new DynamicEntityNotFoundException(pattern.EntityType, entityGlobalId);

		if (ownerGlobalId.HasValue) {
			if (entity is not IOwnedEntity ownedEntity) {
				throw new OwnableEntityNeededException(ownerGlobalId.Value, pattern.EntityType);
			}

			if (ownedEntity.OwnerGlobalID != ownerGlobalId) {
				throw new UnmatchedOwnerException(ownerGlobalId.Value, ownedEntity);
			}
		} else if (entity is IOwnedEntity) {
			throw new UnownableEntityNeededException(pattern.EntityType);
		}

		if (await this.CurrentUploadedFileID(pattern, entityGlobalId, cancellationToken) is FileEntity currentFile && currentFile.GlobalID != globalId) {
			throw new FileAlreadyUploadedException(pattern, entityGlobalId, currentFile.GlobalID);
		}

		var current = globalId.HasValue
			? (await currentFileLoader(globalId, ownerGlobalId, entityGlobalId, pattern)) ?? throw new StaticEntityNotFoundException<FileEntity>(globalId.Value)
			: new FileEntity() { Created = clock.Now(), EntityGlobalID = entityGlobalId, OwnerGlobalID = ownerGlobalId, Pattern = pattern, };

		current.DownloadsCount = 0;
		current.FileName = Path.GetFileName(file.FileName);
		current.LastDownloaded = null;
		current.Title = string.Empty;
		current.Updated = clock.Now();
		current.UploaderID = loggedInUserProvider.GetLoggedInUser()?.GlobalID ?? throw new LoggedInUserNeededException();

		var version = new FileVersionEntity {
			File = current,
			BytesCount = file.Length,
			Extension = extension,
			MimeType = file.ContentType,
		};
		current.VersionGlobalID = version.GlobalID;
		current.Versions.Add(version);

		await session.SaveOrUpdateAsync(current, cancellationToken);
		await session.SaveOrUpdateAsync(version, cancellationToken);

		await using var uploadedFileStream = file.OpenReadStream();

		await s3.PutObjectAsync(
			new PutObjectRequest { BucketName = stortageConfig.BucketName, Key = version.GlobalID.ToString(), InputStream = uploadedFileStream, ContentType = file.ContentType, },
			cancellationToken
		);

		return current;
	}

	async Task<FileEntity?> IFileEntityContract.GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken) {
		return await session.Query<FileEntity>().Where(x => x.GlobalID == fileGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken);
	}

	private async Task<FileEntity> CurrentUploadedFileID(FilePatternEntity pattern, Guid entityGlobalId, CancellationToken cancellationToken = default) {
		var current = await session.Query<FileEntity>().Where(x => x.Pattern == pattern && x.EntityGlobalID == entityGlobalId).SingleOrDefaultAsync(cancellationToken);
		return current;
	}
}