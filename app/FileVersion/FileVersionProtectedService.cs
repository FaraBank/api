using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;

namespace No1.FaraBank.Api.FileVersion;

public class FileVersionProtectedService(IFileVersionEntityContract fileVersionProvider, NHibernate.ISession session) : IFileVersionProtectedContract
{
	Task<PagedOutput<FileVersionProtectedPortable>> IFileVersionProtectedContract.PagedAsync(FileVersionProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return filter.PagedResultAsync<FileVersionEntity, FileVersionProtectedPortable>(session, sortPagination, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable?> IFileVersionProtectedContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return fileVersionProvider.GetByIdAsync(id, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable?> IFileVersionProtectedContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileVersionProvider.GetByGlobalIdAsync(globalId, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable> IFileVersionProtectedContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByIdAsync(id, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable> IFileVersionProtectedContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByGlobalIdAsync(globalId, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<int> IFileVersionProtectedContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteAsync(filter, cancellationToken);
	}

	Task<string[]> IFileVersionProtectedContract.DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByIDs(ids, cancellationToken);
	}
}