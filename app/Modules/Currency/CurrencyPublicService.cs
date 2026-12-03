using No1.FaraBank.Api.Modules.LocalizedResource;

namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyPublicService(ICurrencyCoreContract currencyCoreProvider, ILocalizedResourceProtectedContract localizedResourceProvider) : ICurrencyPublicContract
{
	async Task<IEnumerable<CurrencyPublicPortable>> ICurrencyPublicContract.Currencies(CancellationToken cancellationToken) {
		var entities = await currencyCoreProvider.AllAsync(cancellationToken);
		var resources = await localizedResourceProvider.ByCurrentCultureAndEntityGlobalIdsAsync(entities.Select(x => x.GlobalID), cancellationToken);
		return entities.Select(x => CurrencyPublicPortable.Create(x, resources.Where(xx => xx.EntityGlobalID == x.GlobalID)));
	}
}