using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.BankAccount;

public record BankAccountPublicInput(
	Guid? GlobalID,
	Guid? OwnerGlobalID,
	Guid BankEnterpriseGlobalID,
	[StringLength(256)] string? HelperName,
	[StringLength(256)] string? HolderName,
	[StringLength(32)] string? Number,
	[StringLength(32)] string? CustomerID,
	[StringLength(32)] string? Comment,
	[Required, StringLength(26), RegularExpression(@"\w{2}\d{24}")] string IBAN,
	[Required, StringLength(3)] string Currency
)
{
	internal BankAccountCoreInput Core() => new(
		GlobalID,
		OwnerGlobalID ?? throw new ArgumentNullException(nameof(OwnerGlobalID)),
		BankEnterpriseGlobalID,
		HelperName,
		HolderName,
		Number,
		CustomerID,
		Comment,
		IBAN,
		Currency
	);
}