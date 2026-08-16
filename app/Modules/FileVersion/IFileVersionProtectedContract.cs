using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;

namespace No1.FaraBank.Api.Modules.FileVersion;

public interface IFileVersionProtectedContract : IContract
{
	Task<PagedOutput<FileVersionProtectedPortable>> PagedAsync(FileVersionProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken = default);

	Task<FileVersionProtectedPortable?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<FileVersionProtectedPortable?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<FileVersionProtectedPortable> DeleteByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<FileVersionProtectedPortable> DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<string[]> DeleteByIDs(string[] ids, CancellationToken cancellationToken = default);

	Task<int> DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken = default);

	Task<string> SignedUrl(Guid globalId, CancellationToken cancellationToken = default);

	Task<string> PermanentUrl(Guid globalId, CancellationToken cancellationToken = default);
}