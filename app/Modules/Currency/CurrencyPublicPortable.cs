using No1.FaraBank.Api.Modules.LocalizedResource;

namespace No1.FaraBank.Api.Modules.Currency;

public record CurrencyPublicPortable(Guid GlobalID, string Name, string Key, string Symbol, int OrderIndex)
{
	public static CurrencyPublicPortable Create(CurrencyEntity entity, IEnumerable<LocalizedResourceProtectedPortable> currentCultureLocalizedResources) => new(
		entity.GlobalID,
		currentCultureLocalizedResources.FirstOrDefault(x => x.Key == nameof(Name))?.Value ?? "Name",
		entity.Key,
		entity.Symbol,
		entity.OrderIndex
	);
}