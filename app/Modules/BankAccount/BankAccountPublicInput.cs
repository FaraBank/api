using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.BankAccount;

public record BankAccountPublicInput(
	Guid? GlobalID,
	Guid? OwnerGlobalID,
	Guid BankEnterpriseGlobalID,
	[Required, StringLength(26), RegularExpression(@"\w{2}\d{24}")] string IBAN,
	[Required, StringLength(3)] string Currency,
	[StringLength(256)] string? HelperName,
	[StringLength(256)] string? HolderName,
	[StringLength(32)] string? Number,
	[StringLength(32)] string? CustomerID,
	[StringLength(1024)] string? Comment
)
{
	internal BankAccountCoreInput Core() => new(
		GlobalID,
		OwnerGlobalID ?? throw new ArgumentNullException(nameof(OwnerGlobalID)),
		BankEnterpriseGlobalID,
		IBAN,
		Currency,
		HelperName,
		HolderName,
		Number,
		CustomerID,
		Comment
	);
}