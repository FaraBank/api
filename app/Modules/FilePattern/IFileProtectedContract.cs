using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.FilePattern;

public interface IFileProtectedContract
{
	Task<FileProtectedPortable> DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken);

	Task<FileProtectedPortable> DeleteByIdAsync(long id, CancellationToken cancellationToken);

	Task<string[]> DeleteByIDsAsync(string[] ids, CancellationToken cancellationToken);

	Task<FileProtectedPortable?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken);

	Task<FileProtectedPortable?> GetByIdAsync(long id, CancellationToken cancellationToken);

	Task<PagedOutput<FileProtectedPortable>> PagedAsync(FileProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken);

	Task<FileProtectedPortable?> ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken = default);
}