using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;

namespace No1.FaraBank.Api.Contracts;

public interface IBankEnterpriseContract : IContract
{
	Task<Paged<BankEnterpriseProtectedPortable>> PagedAsync(Pagination<BankEnterpriseEntity> pagination, CancellationToken cancellationToken = default);

	Task<BankEnterpriseProtectedPortable> PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default);
}