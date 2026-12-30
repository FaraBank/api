using NHibernate.Linq;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.BankAccount;

public class BankAccountCoreService(Nession session, IClockContract clock, ICurrencyCoreContract currencyProvider) : ModelServiceBase<BankAccountEntity>(session), IBankAccountCoreContract
{
	async Task<Guid?> IBankAccountCoreContract.GetAccountOwnerGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return await session.Query<BankAccountEntity>().Where(x => x.GlobalID == globalId).Select(x => x.OwnerGlobalID).FirstOrDefaultAsync(cancellationToken);
	}

	async Task<BankAccountEntity> IBankAccountCoreContract.PersistAsync(BankAccountCoreInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input);
		BankEnterpriseEntity? bankEnterprise = await session.Query<BankEnterpriseEntity>().Where(x => x.GlobalID == input.BankEnterpriseGlobalID).FirstOrDefaultAsync(cancellationToken);

		BankAccountEntity? bankAccountByGlobalId;
		if (input.GlobalID.HasValue) {
			bankAccountByGlobalId = await session.Query<BankAccountEntity>().FirstOrDefaultAsync(x => x.GlobalID == input.GlobalID, cancellationToken);
			if (bankAccountByGlobalId is not null && bankAccountByGlobalId.OwnerGlobalID != input.OwnerGlobalID) {
				throw new ParameterException<BankAccountCoreInput>(input, x => x.GlobalID!, $"BankAccount with GlobalID {input.GlobalID} already exists & belongs to another user");
			}
		} else {
			bankAccountByGlobalId = null;
		}

		var bankAccountByIban = session.Query<BankAccountEntity>().FirstOrDefault(x => x.IBAN == input.IBAN);
		if (bankAccountByIban.HasValue() && bankAccountByIban.OwnerGlobalID != input.OwnerGlobalID) {
			throw new BadHttpRequestException($"Already there is a BankAccountEntity with IBAN: {input.IBAN} belongs to another user.");
		}

		if (bankAccountByGlobalId.HasValue() && bankAccountByIban.HasValue() && bankAccountByGlobalId?.GlobalID != bankAccountByIban?.GlobalID) {
			throw new InvalidOperationException();
		}

		var bankAccount = bankAccountByGlobalId ?? bankAccountByIban ?? new BankAccountEntity {
			OwnerGlobalID = input.OwnerGlobalID,
			Created = clock.Now("BankAccountCreate"),
			GlobalID = input.GlobalID ?? Guid.NewGuid(),
		};
		bankAccount.Currency = NullExpressionException.Valuable(await currencyProvider.ByKeyAsync(input.Currency, cancellationToken));
		bankAccount.Updated = clock.Now("BankAccountUpdate");
		bankAccount.CustomerID = input.CustomerID;
		bankAccount.Number = input.Number;
		bankAccount.IBAN = input.IBAN;
		bankAccount.HelperName = input.HelperName;
		bankAccount.HolderName = input.HolderName;
		bankAccount.Comment = input.Comment;
		bankAccount.BankEnterprise = bankEnterprise ?? throw new StaticEntityNotFoundException<BankEnterpriseEntity>(input.BankEnterpriseGlobalID);
		await session.SaveOrUpdateAsync(bankAccount, cancellationToken);
		return bankAccount;
	}
}