using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseService(NHibernate.ISession session) : ModelServiceBase<BankEnterpriseEntity>(session), IBankEnterpriseEntityContract
{
	async Task<BankEnterpriseEntity> IBankEnterpriseEntityContract.PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken) {
		var enterprise = input.GlobalID.HasValue
			? (await GetByGlobalIdAsync(input.GlobalID.Value, x => x, cancellationToken)) ?? throw new StaticEntityNotFoundException<BankEnterpriseEntity>(input.GlobalID.Value)
			: new BankEnterpriseEntity();

		enterprise.Name = input.Name;
		enterprise.BIC = input.BIC;
		await session.SaveOrUpdateAsync(enterprise, cancellationToken);
		return enterprise;
	}
}