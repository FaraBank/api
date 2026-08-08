using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFilePatternContract : IModelServiceContract
{
	Task<FilePatternEntity?> GetByKeyAsync(string patternKey, CancellationToken cancellationToken);

	Task<FilePatternProtectedPortable?> PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken = default);

	Task<PagedOutput<FilePatternProtectedPortable>> PagedAsync(FilePatternProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken = default);

	Task<FilePatternProtectedPortable?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<FilePatternProtectedPortable?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<FilePatternProtectedPortable> DeleteByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<FilePatternProtectedPortable> DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<string[]> DeleteByIDs(string[] ids, CancellationToken cancellationToken = default);

	Task<int> DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken = default);
}