using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Owner;
using No1.FaraBank.Api.Repos.Shared;

namespace No1.FaraBank.Api.Contracts;

public interface IBankAccountContract
{
	Paged<BankAccountOwnerPortable> GetAccounts(Pagination<BankAccountEntity> pagination);

	BankAccountOwnerPortable Persist(BankAccountOwnerInput input);
}