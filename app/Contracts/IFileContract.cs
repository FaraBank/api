using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Protected;

namespace No1.FaraBank.Api.Contracts;

public interface IFileContract : IModelServiceContract
{
	Task<FileEntity?> PersistAsync<TOwnerEntity>(FileUploadInput input, Guid? ownerUserGlobalId, Guid ownerEntityGlobalId, string name, CancellationToken cancellationToken = default);
}