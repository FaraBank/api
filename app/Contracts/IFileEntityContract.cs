using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface IFileEntityContract : IModelServiceContract<FileEntity>
{
	Task<FileEntity> UploadAsync(Guid? ownerGlobalId, Guid? globalId, string patternKey, Guid entityGlobalId, IFormFile file, Func<Guid?, Guid?, Guid, FilePatternEntity, Task<FileEntity?>> currentFileLoader, CancellationToken cancellationToken = default);

	Task<FileEntity?> GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken = default);
}