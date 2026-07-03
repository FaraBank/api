using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Protected;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class BankEnterpriseService(NHibernate.ISession session, IClockContract clock, IFileContract fileProvider) : ModelServiceBase<BankEnterpriseEntity>(session, clock), IBankEnterpriseContract
{
	Task<Paged<BankEnterpriseManagerPortable>> IBankEnterpriseContract.PagedAsync(Pagination<BankEnterpriseEntity> pagination, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	async Task<BankEnterpriseManagerPortable> IBankEnterpriseContract.PersistAsync(BankEnterpriseManagerInput input, CancellationToken cancellationToken) {
		BankEnterpriseEntity bank;
		if (input.GlobalID.HasValue) {
			bank = (await session.Query<BankEnterpriseEntity>().Where(x => x.Deleted == null && x.GlobalID == input.GlobalID.Value).FirstOrDefaultAsync()) ?? throw new EntityNotFoundException<BankEnterpriseEntity>(input.GlobalID.Value);
		} else {
			bank = new BankEnterpriseEntity() { Created = clock.Now("BankOfficialEntity.Created") };
		}

		bank.Updated = clock.Now("BankOfficialEntity.Updated");
		bank.Logo = await fileProvider.ProcessAsync<BankEnterpriseEntity>(bank.Logo, input.Logo, bank.GlobalID, "logo", cancellationToken);
		bank.Name = input.Name;

		await this.PersistAsync(bank, cancellationToken);

		return BankEnterpriseManagerPortable.New(bank);
	}
}