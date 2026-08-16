using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public interface IBankEnterpriseCoreContract : IModelServiceContract<BankEnterpriseEntity>
{
	Task<IEnumerable<TOutput>> AllAsync<TOutput>(Func<BankEnterpriseEntity, TOutput> converter, CancellationToken cancellationToken = default);

	Task<BankEnterpriseEntity> PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default);
}