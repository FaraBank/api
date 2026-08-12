using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionEntityService(NHibernate.ISession session) : ModelServiceBase<FileVersionEntity>(session), IFileVersionEntityContract
{
	Task<int> IFileVersionEntityContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}
}