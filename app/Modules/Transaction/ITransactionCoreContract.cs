using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.Transaction;

public interface ITransactionCoreContract : IModelServiceContract<TransactionEntity>
{
	Task<TransactionEntity> CreateAsync(Guid ownerGlobalId, TransactionCreatePublicInput input, CancellationToken cancellationToken = default);
}