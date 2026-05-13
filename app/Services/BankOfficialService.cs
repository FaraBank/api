using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Manager;

namespace No1.FaraBank.Api.Services;

public class BankOfficialService(BankOfficialRepo repo, IClockContract clock, IFileContract files) : IBankOfficialContract
{
	async Task<BankOfficialManagerPortable> IBankOfficialContract.Persist(BankOfficialManagerInput input, CancellationToken cancellationToken)
	{
		BankOfficialEntity bank;
		if (input.GlobalID.HasValue)
		{
			bank = (await repo.GetBankByGlobalIdAsync(input.GlobalID.Value)) ?? throw new EntityNotFoundException<BankOfficialEntity>(input.GlobalID.Value);
		}
		else
		{
			bank = new BankOfficialEntity() { Created = clock.Now("BankOfficialEntity.Created") };
		}

		bank.Updated = clock.Now("BankOfficialEntity.Updated");
		bank.Logo = await files.ProcessAsync<BankOfficialEntity>(bank.Logo, input.Logo, bank.GlobalID, "logo", cancellationToken);
		bank.Name = input.Name;

		await repo.PersistAsync(bank, cancellationToken);

		return BankOfficialManagerPortable.New(bank);
	}
}