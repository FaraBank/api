using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class BankEnterpriseService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<BankEnterpriseEntity>(session, clock), IBankEnterpriseContract
{
	Task<Paged<BankEnterpriseManagerPortable>> IBankEnterpriseContract.PagedAsync(Pagination<BankEnterpriseEntity> pagination, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	Task<BankEnterpriseManagerPortable> IBankEnterpriseContract.PersistAsync(BankEnterpriseManagerInput input, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}
}