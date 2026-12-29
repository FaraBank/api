using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

public record TransactionPublicPortable(
	Guid GlobalId,
	decimal Amount,
	Guid BackAccountGlobalId,
	decimal? OriginalAmount,
	string? OriginalCurrency,
	Instant Initiated,
	Instant? Completed,
	TransactionSource Source,
	IEnumerable<TransactionReferenceCreatePublicInput> References
)
{
	public static TransactionPublicPortable Create(TransactionEntity transaction) {
		ArgumentNullException.ThrowIfNull(transaction);
		return new TransactionPublicPortable(
			transaction.GlobalID,
			transaction.AmountSigned,
			transaction.BankAccount?.GlobalID ?? Guid.Empty,
			transaction.OriginalAmount,
			transaction.OriginalCurrency.Key,
			transaction.Initialized,
			transaction.Finished,
			transaction.Source,
			[.. transaction.References.Select(x => new TransactionReferenceCreatePublicInput(x.GlobalID, x.Label, x.Reference))]
		);
	}
}