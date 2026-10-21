using Amazon.S3;
using Amazon.S3.Model;
using NHibernate.Criterion;
using NHibernate.Linq;
using No1.Commons.Exceptions;
using No1.Commons.Utility;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.File;

public class FileCoreService(
	IFileVersionCoreContract fileVersionCore,
	StorageConfig storageConfig,
	IAmazonS3 s3,
	IFilePatternEntityContract patternProvider,
	ILoggedInUserContract loggedInUserProvider,
	NHSession session,
	IClockContract clock
) : ModelServiceBase<FileEntity>(session), IFileCoreContract
{
	async Task<FileEntity> IFileCoreContract.UploadAsync(
		Guid? ownerGlobalId,
		Guid? globalId,
		string patternKey,
		Guid entityGlobalId,
		IFormFile file,
		string? path,
		CancellationToken cancellationToken
	) {
		FilePatternEntity pattern = await patternProvider.GetByKeyAsync(patternKey, cancellationToken) ?? throw new StaticEntityNotFoundException<FilePatternEntity>(x => x.Key, patternKey);

		var bucket = pattern.AuthorizationExpression.IsUseless() ? storageConfig.PublicBucketName : storageConfig.PrivateBucketName;

		if (path.IsUseful() && pattern.DownloadMode == Enums.UploadedFileDownloadMode.Proxy) {
			throw new EmptyFileUploadedException();
		}

		if (path.IsUseful()) {
			path = path.Trim().Trim('/');
			string bucketPrefix = $"{bucket}/";
			if (path.StartsWith(bucketPrefix, StringComparison.Ordinal)) {
				path = path[bucketPrefix.Length..];
			}
		}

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

		Type entityType = NullExpressionException.Valuable(TypeUtility.ResolveType(pattern.EntityType));

		object? entity = await session.CreateCriteria(entityType).Add(Restrictions.Eq(nameof(EntityBase.GlobalID), entityGlobalId)).UniqueResultAsync(cancellationToken) ?? throw new DynamicEntityNotFoundException(entityType, entityGlobalId);

		if (ownerGlobalId.HasValue) {
			if (entity is not IOwnedEntity ownedEntity) {
				throw new OwnableEntityNeededException(ownerGlobalId.Value, entityType);
			}

			if (ownedEntity.OwnerGlobalID != ownerGlobalId) {
				throw new UnmatchedEntityOwnerException(ownerGlobalId.Value, ownedEntity);
			}
		} else if (entity is IOwnedEntity) {
			throw new UnownableEntityNeededException(entityType);
		}

		FileEntity? current = await CurrentUploadedFileID(pattern, entityGlobalId, cancellationToken);
		if (current.HasValue()) {
			if (ownerGlobalId.HasValue && current.OwnerGlobalID != ownerGlobalId.Value) {
				throw new UnmatchedFileOwnerException(current.GlobalID, current.OwnerGlobalID, ownerGlobalId.Value);
			}
		} else {
			FileProtectedFilter filter = new() {
				GlobalID = globalId.HasValue ? new ComparableFilter<Guid>(globalId.Value) : null,
				OwnerGlobalID = ownerGlobalId.HasValue ? new ComparableFilter<Guid>(ownerGlobalId.Value) : null,
				EntityGlobalID = new ComparableFilter<Guid>(entityGlobalId),
				Pattern = new EntityFilter<FilePatternEntity>(pattern),
			};

			current = await filter.UniqueResultAsync<FileEntity>(session, cancellationToken);
		}

		if (globalId.HasValue && entity == null) {
			throw new StaticEntityNotFoundException<FileEntity>(globalId.Value);
		}

		current ??= new FileEntity { Created = clock.Now(), EntityGlobalID = entityGlobalId, OwnerGlobalID = ownerGlobalId, Pattern = pattern, };

		current.Bucket = bucket;
		current.DownloadsCount = 0;
		current.FileName = Path.GetFileName(file.FileName);
		current.LastDownloaded = null;
		current.Title = string.Empty;
		current.Updated = clock.Now();
		current.UploaderID = loggedInUserProvider.GetLoggedInUser()?.GlobalID ?? throw new LoggedInUserNeededException();

		FileVersionEntity version = new() {
			File = current,
			BytesCount = file.Length,
			Extension = extension,
			MimeType = file.ContentType,
		};
		current.VersionGlobalID = version.GlobalID;
		current.VersionPermanentUrl = null;
		current.Versions.Add(version);
		current.CustomUrl = path.IsUsable() ? $"/{bucket}/{path}" : null;

		NullExpressionException.Valuable(entityType.GetProperty(pattern.PropertyName)).SetValue(entity, current);

		await session.SaveOrUpdateAsync(current, cancellationToken);
		await session.SaveOrUpdateAsync(version, cancellationToken);
		await session.UpdateAsync(entity, cancellationToken);

		await using Stream uploadedFileStream = file.OpenReadStream();

		await s3.PutObjectAsync(
			new PutObjectRequest {
				BucketName = bucket,
				Key = path.Otherwise(version.GlobalID.ToString()),
				InputStream = uploadedFileStream,
				ContentType = file.ContentType,
			},
			cancellationToken
		);

		current.VersionPermanentUrl = await fileVersionCore.PermanentUrl(version.GlobalID, cancellationToken);
		await session.SaveOrUpdateAsync(current, cancellationToken);

		return current;
	}

	async Task<FileEntity?> IFileCoreContract.GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken) {
		return await session.Query<FileEntity>().Where(x => x.GlobalID == fileGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken);
	}

	async Task<FileEntity?> IFileCoreContract.GetByVersionGlobalID(Guid versionGlobalId, CancellationToken cancellationToken) {
		return await session.Query<FileEntity>().Where(x => x.VersionGlobalID == versionGlobalId).SingleOrDefaultAsync(cancellationToken);
	}

	private async Task<FileEntity> CurrentUploadedFileID(FilePatternEntity pattern, Guid entityGlobalId, CancellationToken cancellationToken = default) {
		FileEntity? current = await session.Query<FileEntity>().Where(x => x.Pattern == pattern && x.EntityGlobalID == entityGlobalId).SingleOrDefaultAsync(cancellationToken);
		return current;
	}
}