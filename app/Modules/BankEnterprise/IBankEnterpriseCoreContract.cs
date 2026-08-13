using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public interface IBankEnterpriseCoreContract : IModelServiceContract<BankEnterpriseEntity>
{
	Task<BankEnterpriseEntity> PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default);
}