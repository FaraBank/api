using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFilePublicContract : IModelServiceContract<FileEntity>
{
	Task<FilePublicPortable?> PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken = default);
}