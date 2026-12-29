using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;

namespace No1.FaraBank.Api.Modules.Transaction;

public class TransactionPublicService(ITransactionCoreContract transactionProvider, ILoggedInUserContract loggedInUserProvider) : ITransactionPublicContract
{
	async Task<TransactionPublicPortable> ITransactionPublicContract.CreateAsync(TransactionCreatePublicInput input, CancellationToken cancellationToken) {
		Guid ownerGlobalId = loggedInUserProvider.GetLoggedInUser()?.GlobalID ?? throw new LoggedInUserNeededException();
		return TransactionPublicPortable.Create(await transactionProvider.CreateAsync(ownerGlobalId, input, cancellationToken));
	}
}