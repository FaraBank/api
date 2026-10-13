using No1.FaraBank.Api.Modules.LocalizedResource;

namespace No1.FaraBank.Api.Modules.Currency;

public record CurrencyProtectedPortable(string Key, string Symbol, string Name, int OrderIndex, LocalizedResourceProtectedPortable[] Resources);