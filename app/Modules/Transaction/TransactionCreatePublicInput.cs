using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

public record TransactionCreatePublicInput(
	Guid? GlobalId,
	decimal Amount,
	Guid BackAccountGlobalId,
	decimal? OriginalAmount,
	string? OriginalCurrency,
	Instant Initiated,
	Instant? Completed,
	TransactionSource Source,
	IEnumerable<TransactionReferenceCreatePublicInput> References
);