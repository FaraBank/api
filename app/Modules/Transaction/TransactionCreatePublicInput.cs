using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.Transaction;

public record TransactionCreatePublicInput(
	Guid? GlobalId,
	decimal Amount,
	Guid BackAccountGlobalId,
	decimal? OriginalAmount,
	[StringLength(FieldLengths.CurrencyKey)] string? OriginalCurrency,
	Instant Initiated,
	Instant? Completed,
	TransactionSource Source,
	IEnumerable<TransactionReferenceCreatePublicInput>? References
);