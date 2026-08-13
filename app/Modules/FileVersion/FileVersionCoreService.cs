using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionCoreService(NHibernate.ISession session) : ModelServiceBase<FileVersionEntity>(session), IFileVersionCoreContract
{
	Task<int> IFileVersionCoreContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		return filter.DeleteResultAsync<FileVersionEntity>(session, cancellationToken);
	}
}