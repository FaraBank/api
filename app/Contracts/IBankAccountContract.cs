using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface IBankAccountContract
{
	IList<BankAccountEntity> GetAccounts();
}