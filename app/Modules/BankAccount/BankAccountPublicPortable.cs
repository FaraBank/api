using NodaTime;

namespace No1.FaraBank.Api.Modules.BankAccount;

public record BankAccountPublicPortable(
	Guid GlobalID,
	bool SyncForced,
	Instant Created,
	Instant Updated,
	string Currency,
	string? HelperName,
	string? HolderName,
	decimal BalanceSigned,
	decimal BalanceAbsolute,
	Instant? BalanceLastUpdate,
	string? Number,
	string IBAN,
	string? CustomerID,
	string? Comment,
	Guid BankEnterpriseGlobalID
)
{
	public static BankAccountPublicPortable Create(BankAccountEntity bankAccount) {
		return new BankAccountPublicPortable(
			bankAccount.GlobalID,
			bankAccount.SyncForced,
			bankAccount.Created,
			bankAccount.Updated,
			bankAccount.Currency.Key,
			bankAccount.HelperName,
			bankAccount.HolderName,
			bankAccount.BalanceSigned,
			bankAccount.BalanceAbsolute,
			bankAccount.BalanceLastUpdate,
			bankAccount.Number,
			bankAccount.IBAN,
			bankAccount.CustomerID,
			bankAccount.Comment,
			bankAccount.BankEnterprise.GlobalID
		);
	}
}