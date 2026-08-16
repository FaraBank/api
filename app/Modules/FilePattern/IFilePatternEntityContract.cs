using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.FilePattern;

public interface IFilePatternEntityContract : IModelServiceContract<FilePatternEntity>
{
	Task<FilePatternEntity?> GetByKeyAsync(string patternKey, CancellationToken cancellationToken);

	Task<FilePatternEntity?> PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken = default);

	Task<int> DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken = default);
}