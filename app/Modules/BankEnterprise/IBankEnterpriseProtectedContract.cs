using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public interface IBankEnterpriseProtectedContract : IContract
{
	Task<BankEnterpriseProtectedPortable> DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<BankEnterpriseProtectedPortable> DeleteByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<string[]> DeleteByIDs(string[] ids, CancellationToken cancellationToken = default);

	Task<BankEnterpriseProtectedPortable?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<BankEnterpriseProtectedPortable?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<PagedOutput<BankEnterpriseProtectedPortable>> PagedAsync(BankEnterpriseProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken = default);

	Task<BankEnterpriseProtectedPortable> PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken);
}