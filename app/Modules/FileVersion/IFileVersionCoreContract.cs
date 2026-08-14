using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.FileVersion;

public interface IFileVersionCoreContract : IModelServiceContract<FileVersionEntity>
{
	Task<int> DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken = default);

	Task<string> Url(Guid globalId, bool permanent, CancellationToken cancellationToken = default);
}