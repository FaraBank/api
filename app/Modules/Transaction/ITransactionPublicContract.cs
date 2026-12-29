using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Modules.Transaction;

public interface ITransactionPublicContract : IContract
{
	Task<TransactionPublicPortable> CreateAsync(TransactionCreatePublicInput input, CancellationToken cancellationToken = default);
}