using NHibernate.Linq;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.BankAccount;

public class BankAccountCoreService(ISession session, IClockContract clock, ICurrencyCoreContract currencyProvider) : ModelServiceBase<BankAccountEntity>(session), IBankAccountCoreContract
{
	async Task<Guid> IBankAccountCoreContract.GetAccountOwnerGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return await session.Query<BankAccountEntity>().Where(x => x.GlobalID == globalId).Select(x => x.OwnerGlobalID).FirstOrDefaultAsync(cancellationToken);
	}

	async Task<BankAccountEntity> IBankAccountCoreContract.PersistAsync(BankAccountPublicInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input);
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);
		var bankEnterprise = session.Query<BankEnterpriseEntity>().Where(x => x.GlobalID == input.BankEnterpriseGlobalID).FirstOrDefaultAsync(cancellationToken);

		BankAccountEntity? bankAccount;
		if (input.GlobalID.HasValue) {
			bankAccount = await session.Query<BankAccountEntity>().FirstOrDefaultAsync(x => x.GlobalID == input.GlobalID, cancellationToken);
			if (bankAccount is not null && bankAccount.OwnerGlobalID != input.OwnerGlobalID) {
				throw new ParameterException<BankAccountPublicInput>(input, x => x.GlobalID!, $"BankAccount with GlobalID {input.GlobalID} already exists & belongs to another user");
			}
		} else {
			bankAccount = session.Query<BankAccountEntity>().FirstOrDefault(x => x.OwnerGlobalID == input.OwnerGlobalID && x.IBAN == input.IBAN);
			if (bankAccount != null) {
				throw new ArgumentException($"Already there is a BankAccountEntity with IBAN: {input.IBAN} for user: {input.OwnerGlobalID}");
			}
		}

		bankAccount ??= new BankAccountEntity {
			OwnerGlobalID = input.OwnerGlobalID!.Value,
			Created = clock.Now("BankAccountCreate"),
			GlobalID = input.GlobalID ?? Guid.NewGuid(),
		};
		bankAccount.Currency = NullExpressionException.Valuable(await currencyProvider.ByKeyAsync(input.Currency, cancellationToken));
		bankAccount.Updated = clock.Now("BankAccountUpdate");
		bankAccount.CustomerID = input.CustomerID;
		bankAccount.Number = input.Number;
		bankAccount.IBAN = input.IBAN;
		bankAccount.Name = input.Name;
		bankAccount.Comment ??= string.Empty;
		bankAccount.BankEnterprise = await bankEnterprise ?? throw new StaticEntityNotFoundException<BankEnterpriseEntity>(input.BankEnterpriseGlobalID);
		await session.SaveOrUpdateAsync(bankAccount, cancellationToken);
		return bankAccount;
	}
}