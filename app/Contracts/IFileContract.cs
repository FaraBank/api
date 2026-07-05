using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFileContract : IModelServiceContract
{
	Task<FileProtected?> ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken = default);

	Task<FilePublic?> PublicUploadAsync(FileUploadPublicInput input, CancellationToken cancellationToken = default);
}