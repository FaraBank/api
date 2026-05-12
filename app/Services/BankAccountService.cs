using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Services;

public class BankAccountService : IBankAccountContract
{
	IList<BankAccountEntity> IBankAccountContract.GetAccounts()
	{
		throw new NotImplementedException();
	}
}