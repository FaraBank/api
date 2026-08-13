using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.FilePattern;

namespace No1.FaraBank.Api.Services.Impl;

public class FilePatternProtectedService(IFilePatternEntityContract filePatternProvider, NHibernate.ISession session) : IFilePatternProtectedContract
{
	async Task<FilePatternProtectedPortable?> IFilePatternProtectedContract.PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken) {
		return (await filePatternProvider.PersistAsync(input, cancellationToken)) is { } entity ? FilePatternProtectedPortable.Create(entity) : null;
	}

	Task<PagedOutput<FilePatternProtectedPortable>> IFilePatternProtectedContract.PagedAsync(FilePatternProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return filter.PagedResultAsync<FilePatternEntity, FilePatternProtectedPortable>(session, sortPagination, FilePatternProtectedPortable.Create, cancellationToken);
	}

	Task<FilePatternProtectedPortable?> IFilePatternProtectedContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return filePatternProvider.GetByIdAsync(id, FilePatternProtectedPortable.Create, cancellationToken);
	}

	Task<FilePatternProtectedPortable?> IFilePatternProtectedContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return filePatternProvider.GetByGlobalIdAsync(globalId, FilePatternProtectedPortable.Create, cancellationToken);
	}

	Task<FilePatternProtectedPortable> IFilePatternProtectedContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		return filePatternProvider.DeleteByIdAsync(id, FilePatternProtectedPortable.Create, cancellationToken);
	}

	Task<FilePatternProtectedPortable> IFilePatternProtectedContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return filePatternProvider.DeleteByGlobalIdAsync(globalId, FilePatternProtectedPortable.Create, cancellationToken);
	}

	Task<int> IFilePatternProtectedContract.DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken) {
		return filePatternProvider.DeleteAsync(filter, cancellationToken);
	}

	Task<string[]> IFilePatternProtectedContract.DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		return filePatternProvider.DeleteByIDs(ids, cancellationToken);
	}
}