using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.File;

public interface IFileCoreContract : IModelServiceContract<FileEntity>
{
	Task<FileEntity> UploadAsync(Guid? ownerGlobalId, Guid? globalId, string patternKey, Guid entityGlobalId, IFormFile file, string? path = null, CancellationToken cancellationToken = default);

	Task<FileEntity?> GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken = default);

	Task<FileEntity?> GetByVersionGlobalID(Guid versionGlobalId, CancellationToken cancellationToken = default);
}