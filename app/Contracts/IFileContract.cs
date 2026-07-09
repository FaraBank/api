using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFileContract : IModelServiceContract
{
	Task<FileProtectedPortable?> ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken = default);

	Task<FilePublicPortable?> PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken = default);
}