using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.FileVersion;

public interface IFileVersionEntityService : IModelServiceContract<FileVersionEntity>
{
	Task<int> DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken = default);
}