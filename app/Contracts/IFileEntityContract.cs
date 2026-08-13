using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Contracts;

public interface IFileEntityContract : IModelServiceContract<FileEntity>
{
	Task<FileEntity> UploadAsync(Guid? ownerGlobalId, Guid? globalId, string patternKey, Guid entityGlobalId, IFormFile file, CancellationToken cancellationToken = default);

	Task<FileEntity?> GetByGlobalIdAndOwnerIdAsync(Guid fileGlobalId, Guid ownerGlobalId, CancellationToken cancellationToken = default);
}