using No1.FaraBank.Api.Portables.Manager;

namespace No1.FaraBank.Api.Contracts;

public interface IBankOfficialContract
{
	Task<BankOfficialManagerPortable> Persist(BankOfficialManagerInput input, CancellationToken cancellationToken = default);
}