using JetBrains.Annotations;
using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos;

[UsedImplicitly]
public class BankEnterpriseRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationRolePermissionEntity>(session, clock)
{
	public async Task<BankEnterpriseEntity?> GetBankByGlobalIdAsync(Guid globalId) {
		return await session.Query<BankEnterpriseEntity>().Where(x => x.Deleted == null && x.GlobalID == globalId).FirstOrDefaultAsync();
	}

	public async Task PersistAsync(BankEnterpriseEntity bank, CancellationToken cancellationToken = default) {
		await session.SaveOrUpdateAsync(bank, cancellationToken);
	}
}