using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Owner;
using No1.FaraBank.Api.Repos;
using No1.FaraBank.Api.Repos.Shared;

namespace No1.FaraBank.Api.Services;

public class BankAccountService(BankAccountRepo repo) : IBankAccountContract
{
	Paged<BankAccountOwnerPortable> IBankAccountContract.GetAccounts(Pagination<BankAccountEntity> pagination)
	{
		throw new NotImplementedException();
	}

	BankAccountOwnerPortable IBankAccountContract.Persist(BankAccountOwnerInput input)
	{
		ArgumentNullException.ThrowIfNull(input);

		repo.Load();
	}
}