using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Modules.BankAccount;

namespace No1.FaraBank.Api.Contracts;

public interface IBankAccountContract : IContract
{
	Task<Guid> GetAccountOwnerGlobalIdAsync(long id, CancellationToken cancellationToken = default);

	Task<BankAccountOwnerPortable> GetAccountAsync(long id, CancellationToken cancellationToken = default);

	Task<PagedOutput<BankAccountOwnerPortable>> GetAccountsAsync(PagedInput pagination, CancellationToken cancellationToken = default);

	Task<BankAccountOwnerPortable> PersistAsync(Guid ownerId, BankAccountOwnerInput input, CancellationToken cancellationToken = default);
}