using No1.FaraBank.Api.Data;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.BankAccount;

public record BankAccountCoreInput(
	Guid? GlobalID,
	Guid OwnerGlobalID,
	Guid BankEnterpriseGlobalID,
	[Required, StringLength(FieldLengths.BankAccountIBAN), RegularExpression(@"\w{2}\d{24}")] string IBAN,
	[Required, StringLength(FieldLengths.CurrencyKey)] string Currency,
	[StringLength(FieldLengths.BankAccountHelperName)] string? HelperName,
	[StringLength(FieldLengths.BankAccountHolderName)] string? HolderName,
	[StringLength(FieldLengths.BankAccountNumber)] string? Number,
	[StringLength(FieldLengths.BankAccountCustomerID)] string? CustomerID,
	[StringLength(FieldLengths.BankAccountComment)] string? Comment
);