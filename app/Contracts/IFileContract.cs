using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFileContract : IModelServiceContract<FileEntity>
{
	Task<FileProtectedPortable?> ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken = default);

	Task<FilePublicPortable?> PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken = default);

	Task<PagedOutput<FileProtectedPortable>> PagedAsync(FileProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken = default);
}