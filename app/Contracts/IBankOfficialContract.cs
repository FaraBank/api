using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Manager;

namespace No1.FaraBank.Api.Contracts;

public interface IBankOfficialContract
{
	Task<Paged<BankOfficialManagerPortable>> PagedAsync(Pagination<BankOfficialEntity> pagination, CancellationToken cancellationToken = default);

	Task<BankOfficialManagerPortable> PersistAsync(BankOfficialManagerInput input, CancellationToken cancellationToken = default);
}