using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Currency;
using NodaTime;

namespace No1.FaraBank.Api.Modules.BankAccount;

public class BankAccountEntity : EntityBase, IOwnedEntity
{
	public virtual CurrencyEntity Currency { get; set; } = null!;

	[TextLength(Length = FieldLengths.BankAccountHelperName)]
	public virtual string? HelperName { get; set; }

	[TextLength(Length = FieldLengths.BankAccountHolderName)]
	public virtual string? HolderName { get; set; }

	public virtual decimal BalanceSigned { get; set; } = 0;

	public virtual decimal BalanceAbsolute { get; set; } = 0;

	[TextLength(Length = FieldLengths.BankAccountNumber)]
	public virtual string? Number { get; set; }

	[TextLength(Length = FieldLengths.BankAccountIBAN)]
	public virtual string IBAN { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.BankAccountCustomerID)]
	public virtual string? CustomerID { get; set; }

	[TextLength(Length = FieldLengths.BankAccountComment)]
	public virtual string? Comment { get; set; }

	public virtual Instant? BalanceLastUpdate { get; set; }

	public virtual BankEnterpriseEntity BankEnterprise { get; set; } = null!;

	public virtual Guid OwnerGlobalID { get; init; }
}