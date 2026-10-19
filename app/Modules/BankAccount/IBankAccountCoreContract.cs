using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.BankAccount;

public interface IBankAccountCoreContract : IModelServiceContract<BankAccountEntity>
{
	Task<Guid> GetAccountOwnerGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<BankAccountEntity> PersistAsync(BankAccountPublicInput input, CancellationToken cancellationToken = default);
}