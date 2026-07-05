using NHibernate.Linq;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FileService(FileStortageConfig fileStortageConfig, IFilePatternContract patternProvider, ILoggedInUserContract loggedInUserProvider, NHibernate.ISession session, IClockContract clock) : ModelServiceBase<FileEntity>(session, clock), IFileContract
{
	async Task<FileProtected?> IFileContract.ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken) {
		var fileEntity = await this.UploadFile(input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, () => this.GetByGlobalIdAsync(input.GlobalID!.Value, cancellationToken), cancellationToken);

		return FileProtected.Create(fileEntity);
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "_")]
	async Task<FilePublic?> IFileContract.PublicUploadAsync(FileUploadPublicInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);

		var fileEntity = await this.UploadFile(input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, () => this.GetByGlobalIdAndOwnerIdAsync(input.GlobalID!.Value, input.OwnerGlobalID!.Value, cancellationToken), cancellationToken);

		return FilePublic.Create(fileEntity);
	}

	private static string StorageBasePath(StorageLocation storageLocation, FileStortageConfig fileStortageConfig) {
		return storageLocation switch {
			StorageLocation.Secured => fileStortageConfig.SecuredDownloadFilesPhysicalLocation,
			StorageLocation.Direct => fileStortageConfig.DirectDownloadFilesPhysicalLocation,
			_ => throw new UnsupportedEnumException<StorageLocation>(storageLocation),
		};
	}

	private async Task<FileEntity> UploadFile(Guid? globalId, string patternKey, Guid entityGlobalId, IFormFile file, Func<Task<FileEntity?>> currentFileLoader, CancellationToken cancellationToken) {
		var pattern = await patternProvider.GetByKeyAsync(patternKey, cancellationToken) ?? throw new EntityNotFoundGenericException<FilePatternEntity>(x => x.Key, patternKey);

		_ = await session.CreateCriteria(pattern.EntityType).Add(NHibernate.Criterion.Restrictions.Eq(nameof(EntityBase.GlobalID), entityGlobalId)).UniqueResultAsync(cancellationToken) ?? throw new EntityNotFoundPlainException(pattern.EntityType, entityGlobalId);

		if (await this.CurrentUploadedFileID(globalId, pattern, entityGlobalId, cancellationToken) is Guid currentFileId && currentFileId != Guid.Empty) {
			throw new FileAlreadyUploadedException(pattern, entityGlobalId, currentFileId);
		}

		string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
		if (extension.IsUseless()) {
			throw new UncompleteFileUploadException("Extension of file can not found.");
		}

		if (!pattern.Extensions.ToLowerInvariant().Split("|").Contains(extension.Trim('.'))) {
			throw new UnsupportedFileException(extension, pattern.Extensions);
		}

		var current = globalId.HasValue
			? (await currentFileLoader()) ?? throw new EntityNotFoundGenericException<FileEntity>(globalId.Value)
			: new FileEntity() { Created = clock.Now() };

		var pathParts = new List<int>(10);
		var hashCode = Math.Abs(current.GlobalID.GetHashCode());
		while (hashCode > 0) {
			pathParts.Add(hashCode % 10);
			hashCode /= 10;
		}

		var pathId = string.Join("/", pathParts);

		current.DirectDownloadAllowed = false;
		current.DownloadsCount = 0;
		current.EntityGlobalID = entityGlobalId;
		current.FileName = Path.GetFileName(file.FileName);
		current.LastDownloaded = null;
		current.OwnerGlobalID = null;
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
		version.PhysicalPath = $"{StorageBasePath(pattern.StorageLocation, fileStortageConfig)}/{Math.Abs(pattern.EntityType.Name.GetHashCode())}/{pathId}/{entityGlobalId}-{pattern.PropertName}-{version.GlobalID}{extension}";
		current.FileVersion = version;

		var path = NullExpressionException.Exec(() => Path.GetDirectoryName(version.PhysicalPath));
		Directory.CreateDirectory(path);
		await using var stream = new FileStream(version.PhysicalPath, FileMode.Create);
		await file.CopyToAsync(stream, cancellationToken);

		await session.SaveOrUpdateAsync(current, cancellationToken);
		await session.SaveOrUpdateAsync(version, cancellationToken);

		return current;
	}

	private async Task<FileEntity?> GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken = default) {
		return await session.Query<FileEntity>().Where(x => x.Deleted == null && x.GlobalID == fileGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken);
	}

	private async Task<Guid?> CurrentUploadedFileID(Guid? fileGlobalId, FilePatternEntity pattern, Guid entityGlobalId, CancellationToken cancellationToken = default) {
		return await session.Query<FileEntity>().Where(x => x.Deleted == null && x.GlobalID != fileGlobalId && x.Pattern == pattern && x.EntityGlobalID == entityGlobalId).Select(x => x.GlobalID).SingleOrDefaultAsync(cancellationToken);
	}
}