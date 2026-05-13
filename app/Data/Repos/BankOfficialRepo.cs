using NHibernate.Linq;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Data.Repos;

public class BankOfficialRepo(NHibernate.ISession session)
{
	internal async Task<BankOfficialEntity?> GetBankByGlobalIdAsync(Guid globalId)
	{
		return await session.Query<BankOfficialEntity>().Where(x => x.Deleted == null && x.GlobalID == globalId).FirstOrDefaultAsync();
	}

	internal async Task PersistAsync(BankOfficialEntity bank, CancellationToken cancellationToken = default)
	{
		await session.SaveOrUpdateAsync(bank, cancellationToken);
	}
}