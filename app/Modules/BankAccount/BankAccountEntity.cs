using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Currency;
using NodaTime;

namespace No1.FaraBank.Api.Modules.BankAccount;

public class BankAccountEntity : EntityBase, IOwnedEntity
{
	public virtual CurrencyEntity Currency { get; set; } = null!;

	public virtual string? HelperName { get; set; }

	public virtual string? HolderName { get; set; }

	public virtual decimal BalanceSigned { get; set; } = 0;

	public virtual decimal BalanceAbsolute { get; set; } = 0;

	public virtual string? Number { get; set; }

	public virtual string IBAN { get; set; } = string.Empty;

	public virtual string? CustomerID { get; set; }

	public virtual string? Comment { get; set; }

	public virtual Instant? BalanceLastUpdate { get; set; }

	public virtual BankEnterpriseEntity BankEnterprise { get; set; } = null!;

	public virtual Guid OwnerGlobalID { get; init; }
}