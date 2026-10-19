using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.BankAccount;

public class BankAccountPublicService(ISession session, IBankAccountCoreContract bankAccountProvider) : ModelServiceBase<BankAccountEntity>(session), IBankAccountPublicContract
{
	async Task<BankAccountPublicPortable?> IBankAccountPublicContract.GetAccountAsync(Guid globalId, CancellationToken cancellationToken) {
		return await bankAccountProvider.GetByGlobalIdAsync(globalId, BankAccountPublicPortable.Create, cancellationToken);
	}

	Task<PagedOutput<BankAccountPublicPortable>> IBankAccountPublicContract.GetAccountsAsync(PagedInput pagination, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	async Task<BankAccountPublicPortable> IBankAccountPublicContract.PersistAsync(BankAccountPublicInput input, CancellationToken cancellationToken) {
		return BankAccountPublicPortable.Create(await bankAccountProvider.PersistAsync(input, cancellationToken));
	}
}