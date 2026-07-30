using Amazon.S3;
using Amazon.S3.Model;
using NHibernate.Linq;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FileService(StorageConfig stortageConfig, IAmazonS3 s3, IFilePatternContract patternProvider, ILoggedInUserContract loggedInUserProvider, NHibernate.ISession session, IClockContract clock) : ModelServiceBase<FileEntity>(session, clock), IFileContract
{
	async Task<FileProtectedPortable?> IFileContract.ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken) {
		var fileEntity = await this.UploadFile(null, input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, () => this.GetByGlobalIdAsync(input.GlobalID!.Value, cancellationToken), cancellationToken);

		return FileProtectedPortable.Create(fileEntity);
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "_")]
	async Task<FilePublicPortable?> IFileContract.PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);

		var fileEntity = await this.UploadFile(input.OwnerGlobalID, input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, () => this.GetByGlobalIdAndOwnerIdAsync(input.GlobalID!.Value, input.OwnerGlobalID!.Value, cancellationToken), cancellationToken);

		return FilePublicPortable.Create(fileEntity);
	}

	private async Task<FileEntity> UploadFile(Guid? ownerGlobalId, Guid? globalId, string patternKey, Guid entityGlobalId, IFormFile file, Func<Task<FileEntity?>> currentFileLoader, CancellationToken cancellationToken) {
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
			? (await currentFileLoader()) ?? throw new StaticEntityNotFoundException<FileEntity>(globalId.Value)
			: new FileEntity() { Created = clock.Now() };

		current.DownloadsCount = 0;
		current.EntityGlobalID = entityGlobalId;
		current.FileName = Path.GetFileName(file.FileName);
		current.LastDownloaded = null;
		current.OwnerGlobalID = ownerGlobalId;
		current.Pattern = pattern;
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

	private async Task<FileEntity?> GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken = default) {
		return await session.Query<FileEntity>().Where(x => x.Deleted == null && x.GlobalID == fileGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken);
	}

	private async Task<FileEntity> CurrentUploadedFileID(FilePatternEntity pattern, Guid entityGlobalId, CancellationToken cancellationToken = default) {
		var current = await session.Query<FileEntity>().Where(x => x.Deleted == null && x.Pattern == pattern && x.EntityGlobalID == entityGlobalId).SingleOrDefaultAsync(cancellationToken);
		return current;
	}
}