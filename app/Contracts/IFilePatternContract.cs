using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IFilePatternContract : IModelServiceContract
{
	Task<FilePatternEntity?> GetByKeyAsync(string patternKey, CancellationToken cancellationToken);

	Task<FilePatternProtectedPortable?> PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken = default);
}