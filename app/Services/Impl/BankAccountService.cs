using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class BankAccountService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<BankAccountEntity>(session), IBankAccountContract
{
	Task<BankAccountOwnerPortable> IBankAccountContract.GetAccountAsync(long id, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	async Task<Guid> IBankAccountContract.GetAccountOwnerGlobalIdAsync(long id, CancellationToken cancellationToken) {
		return await session.Query<BankAccountEntity>().Where(x => x.ID == id).Select(x => x.OwnerGlobalID).FirstOrDefaultAsync(cancellationToken: cancellationToken);
	}

	Task<PagedOutput<BankAccountOwnerPortable>> IBankAccountContract.GetAccountsAsync(PagedInput pagination, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	async Task<BankAccountOwnerPortable> IBankAccountContract.PersistAsync(Guid ownerId, BankAccountOwnerInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input);
		var bankEnterprise = session.Query<BankEnterpriseEntity>().Where(x => x.GlobalID == input.GlobalID).FirstOrDefaultAsync(cancellationToken: cancellationToken);

		BankAccountEntity? bankAccount;
		if (input.GlobalID.HasValue) {
			bankAccount = (await session.Query<BankAccountEntity>().FirstOrDefaultAsync(x => x.GlobalID == input.GlobalID && x.OwnerGlobalID == ownerId, cancellationToken: cancellationToken)) ?? throw new ArgumentException($"No BankAccountEntity with GlobalID: {input.GlobalID} found for user: {ownerId}");
		} else {
			bankAccount = session.Query<BankAccountEntity>().FirstOrDefault(x => x.OwnerGlobalID == ownerId && x.IBAN == input.IBAN);
			if (bankAccount != null) {
				throw new ArgumentException($"Already there is a BankAccountEntity with IBAN: {input.IBAN} for user: {ownerId}");
			}
		}

		bankAccount ??= new BankAccountEntity() { OwnerGlobalID = ownerId, Created = clock.Now("BankAccountCreate") };
		bankAccount.Currency = input.Currency;
		bankAccount.Updated = clock.Now("BankAccountUpdate");
		bankAccount.CustomerID = input.CustomerID;
		bankAccount.Number = input.Number;
		bankAccount.IBAN = input.IBAN;
		bankAccount.Name = input.Name;
		bankAccount.BankEnterprise = (await bankEnterprise) ?? throw new StaticEntityNotFoundException<BankEnterpriseEntity>(input.BankEnterpriseGlobalID);
		return BankAccountOwnerPortable.New(bankAccount);
	}
}