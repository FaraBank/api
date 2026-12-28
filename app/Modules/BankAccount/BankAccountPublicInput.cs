using No1.FaraBank.Api.Data;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.BankAccount;

public record BankAccountPublicInput(
	Guid? GlobalID,
	Guid? OwnerGlobalID,
	Guid BankEnterpriseGlobalID,
	[Required, StringLength(FieldLengths.BankAccountIBAN), RegularExpression(@"\w{2}\d{24}")] string IBAN,
	[Required, StringLength(FieldLengths.CurrencyKey)] string Currency,
	[StringLength(FieldLengths.BankAccountHelperName)] string? HelperName,
	[StringLength(FieldLengths.BankAccountHolderName)] string? HolderName,
	[StringLength(FieldLengths.BankAccountNumber)] string? Number,
	[StringLength(FieldLengths.BankAccountCustomerID)] string? CustomerID,
	[StringLength(FieldLengths.BankAccountComment)] string? Comment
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