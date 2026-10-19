using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;

namespace No1.FaraBank.Api.Modules.BankAccount;

public interface IBankAccountPublicContract : IContract
{
	Task<BankAccountPublicPortable?> GetAccountAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<PagedOutput<BankAccountPublicPortable>> GetAccountsAsync(PagedInput pagination, CancellationToken cancellationToken = default);

	Task<BankAccountPublicPortable> PersistAsync(BankAccountPublicInput input, CancellationToken cancellationToken = default);
}