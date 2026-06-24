using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos;

public class FileRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationRolePermissionEntity>(session, clock)
{
	public async Task DeleteAsync(FileEntity file, CancellationToken cancellationToken = default) {
		file.Deleted = clock.Now();
		await session.UpdateAsync(file, cancellationToken);
	}

	public async Task<FileEntity?> GetBankByGlobalID(Guid globalId, CancellationToken cancellationToken = default) {
		return await session.Query<FileEntity>().Where(x => x.Deleted == null && x.GlobalID == globalId).FirstOrDefaultAsync(cancellationToken);
	}

	public async Task Persist(FileEntity file, CancellationToken cancellationToken = default) {
		await session.SaveOrUpdateAsync(file, cancellationToken);
	}
}