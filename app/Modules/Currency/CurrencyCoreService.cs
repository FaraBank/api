using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyCoreService(Nession session) : ModelServiceBase<CurrencyEntity>(session), ICurrencyCoreContract
{
	async Task<IEnumerable<CurrencyEntity>> ICurrencyCoreContract.AllAsync(CancellationToken cancellationToken) {
		return await session.Query<CurrencyEntity>().OrderBy(x => x.OrderIndex).ToListAsync(cancellationToken: cancellationToken);
	}

	async Task<CurrencyEntity?> ICurrencyCoreContract.ByKeyAsync(string currency, CancellationToken cancellationToken) {
		var queryableCurrency = currency.ToUpperInvariant();
		return await session.Query<CurrencyEntity>().Where(x => x.Key.ToUpperInvariant() == queryableCurrency).FirstOrDefaultAsync(cancellationToken);
	}
}