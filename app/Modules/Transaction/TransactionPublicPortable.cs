using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

public record TransactionPublicPortable(
	Guid GlobalId,
	decimal Amount,
	Guid BankAccountGlobalId,
	decimal? OriginalAmount,
	string? OriginalCurrency,
	Instant Initiated,
	Instant? Finished,
	TransactionSource Source,
	IEnumerable<TransactionReferencePublicPortable> References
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
			transaction.Initiated,
			transaction.Finished,
			transaction.Source,
			[.. transaction.References.Select(TransactionReferencePublicPortable.Create)]
		);
	}
}