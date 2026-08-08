using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFilePatternContract : IModelServiceContract<FilePatternEntity>
{
	Task<FilePatternEntity?> GetByKeyAsync(string patternKey, CancellationToken cancellationToken);

	Task<FilePatternEntity?> PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken = default);

	Task<PagedOutput<FilePatternEntity>> PagedAsync(FilePatternProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken = default);

	Task<int> DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken = default);
}