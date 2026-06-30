using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Owner;

namespace No1.FaraBank.Api.Contracts;

public interface IBankAccountContract : IAutoRegisterContractService
{
	Task<Guid> GetAccountOwnerGlobalIdAsync(long id, CancellationToken cancellationToken = default);

	Task<BankAccountOwnerPortable> GetAccountAsync(long id, CancellationToken cancellationToken = default);

	Task<Paged<BankAccountOwnerPortable>> GetAccountsAsync(Pagination<BankAccountEntity> pagination, CancellationToken cancellationToken = default);

	Task<BankAccountOwnerPortable> PersistAsync(Guid ownerId, BankAccountOwnerInput input, CancellationToken cancellationToken = default);
}