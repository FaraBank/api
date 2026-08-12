using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseService(NHibernate.ISession session) : ModelServiceBase<BankEnterpriseEntity>(session), IBankEnterpriseEntityContract
{
	async Task<BankEnterpriseEntity> IBankEnterpriseEntityContract.PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken) {
		var enterprise = new BankEnterpriseEntity() { Name = input.Name, };
		await session.SaveOrUpdateAsync(enterprise, cancellationToken);
		return enterprise;
	}
}