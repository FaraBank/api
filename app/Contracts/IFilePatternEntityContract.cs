using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.FilePattern;

namespace No1.FaraBank.Api.Contracts;

public interface IFilePatternEntityContract : IModelServiceContract<FilePatternEntity>
{
	Task<FilePatternEntity?> GetByKeyAsync(string patternKey, CancellationToken cancellationToken);

	Task<FilePatternEntity?> PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken = default);

	Task<int> DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken = default);
}