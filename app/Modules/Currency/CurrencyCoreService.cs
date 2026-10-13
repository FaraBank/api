using FluentNHibernate.MappingModel;
using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyCoreService(NHSession session) : ModelServiceBase<CurrencyEntity>(session), ICurrencyCoreContract
{
	async Task<CurrencyEntity?> ICurrencyCoreContract.ByKeyAsync(string currency, CancellationToken cancellationToken) {
		return await session.Query<CurrencyEntity>().Where(x => x.Key.ContentEquals(currency)).FirstOrDefaultAsync(cancellationToken);
	}
}