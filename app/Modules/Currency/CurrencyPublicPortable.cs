using No1.FaraBank.Api.Modules.LocalizedResource;

namespace No1.FaraBank.Api.Modules.Currency;

public record CurrencyPublicPortable(Guid GlobalID, string Flag, string Name, string Key, string Symbol, int OrderIndex)
{
	public static CurrencyPublicPortable Create(CurrencyEntity entity, IEnumerable<LocalizedResourceProtectedPortable> currentCultureLocalizedResources) => new(
		entity.GlobalID,
		entity.Flag,
		currentCultureLocalizedResources.FirstOrDefault(x => x.Key == nameof(Name))?.Value ?? "[Unspecified Name]",
		entity.Key,
		entity.Symbol,
		entity.OrderIndex
	);
}