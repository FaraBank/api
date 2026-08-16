using NHibernate.Linq;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseCoreService(ISession session) : ModelServiceBase<BankEnterpriseEntity>(session), IBankEnterpriseCoreContract
{
	async Task<IEnumerable<TOutput>> IBankEnterpriseCoreContract.AllAsync<TOutput>(Func<BankEnterpriseEntity, TOutput> converter, CancellationToken cancellationToken) {
		return (await session.Query<BankEnterpriseEntity>().ToListAsync(cancellationToken)).Select(converter);
	}

	async Task<BankEnterpriseEntity> IBankEnterpriseCoreContract.PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken) {
		BankEnterpriseEntity enterprise = input.GlobalID.HasValue
			? await GetByGlobalIdAsync(input.GlobalID.Value, x => x, cancellationToken) ?? throw new StaticEntityNotFoundException<BankEnterpriseEntity>(input.GlobalID.Value)
			: new BankEnterpriseEntity();

		enterprise.Name = input.Name;
		enterprise.BIC = input.BIC;
		await session.SaveOrUpdateAsync(enterprise, cancellationToken);
		return enterprise;
	}
}