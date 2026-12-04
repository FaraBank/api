namespace No1.FaraBank.Api.Modules.Transaction;

public interface ITransactionPublicContract
{
	Task<TransactionPublicPortable> CreateAsync(TransactionCreatePublicInput input);
}