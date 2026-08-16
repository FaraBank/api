using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseProtectedService(IBankEnterpriseCoreContract bankEnterpriseProvider, ISession session) : IBankEnterpriseProtectedContract
{
	Task<PagedOutput<BankEnterpriseProtectedPortable>> IBankEnterpriseProtectedContract.PagedAsync(BankEnterpriseProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return filter.PagedResultAsync<BankEnterpriseEntity, BankEnterpriseProtectedPortable>(session, sortPagination, BankEnterpriseProtectedPortable.Create, cancellationToken);
	}

	Task<BankEnterpriseProtectedPortable?> IBankEnterpriseProtectedContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return bankEnterpriseProvider.GetByIdAsync(id, BankEnterpriseProtectedPortable.Create, cancellationToken);
	}

	Task<BankEnterpriseProtectedPortable?> IBankEnterpriseProtectedContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return bankEnterpriseProvider.GetByGlobalIdAsync(globalId, BankEnterpriseProtectedPortable.Create, cancellationToken);
	}

	Task<BankEnterpriseProtectedPortable> IBankEnterpriseProtectedContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		return bankEnterpriseProvider.DeleteByIdAsync(id, BankEnterpriseProtectedPortable.Create, cancellationToken);
	}

	Task<BankEnterpriseProtectedPortable> IBankEnterpriseProtectedContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return bankEnterpriseProvider.DeleteByGlobalIdAsync(globalId, BankEnterpriseProtectedPortable.Create, cancellationToken);
	}

	Task<string[]> IBankEnterpriseProtectedContract.DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		return bankEnterpriseProvider.DeleteByIDsAsync(ids, cancellationToken);
	}

	async Task<BankEnterpriseProtectedPortable> IBankEnterpriseProtectedContract.PersistAsync(BankEnterpriseProtectedParam input, CancellationToken cancellationToken) {
		return BankEnterpriseProtectedPortable.Create(await bankEnterpriseProvider.PersistAsync(input, cancellationToken));
	}
}