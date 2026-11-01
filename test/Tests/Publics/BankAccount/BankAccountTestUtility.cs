using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Currency;
using test.Tests.Protecteds.BankEnterprise;

namespace test.Tests.Publics.BankAccount;

internal static class BankAccountTestUtility
{
	public static readonly Guid OwnerGlobalId = Guid.Parse("bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035");

	public static BankAccountPublicInput Input(Guid bankEnterpriseGlobalId, string iban, Guid? globalId = null, string currency = "IRR") {
		return new BankAccountPublicInput(globalId, OwnerGlobalId, bankEnterpriseGlobalId, iban, currency, "Salary", "Mine", "100", "cust", null);
	}

	public static async Task<BankAccountEntity> EnsureAccountAsync(Nession session, Guid ownerGlobalId, string iban) {
		ArgumentNullException.ThrowIfNull(session);
		CurrencyEntity currency = await session.Query<CurrencyEntity>().Where(x => x.Key == "IRR").SingleAsync();
		BankEnterpriseEntity bank = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(session);
		BankAccountEntity account = new() {
			OwnerGlobalID = ownerGlobalId,
			Currency = currency,
			BankEnterprise = bank,
			IBAN = iban,
			Number = "100",
			CustomerID = "cust",
			Comment = "note",
			HelperName = "Salary",
		};
		await session.SaveAsync(account);
		await session.FlushAsync();
		return account;
	}
}