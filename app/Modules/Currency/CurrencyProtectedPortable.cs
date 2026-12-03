using No1.FaraBank.Api.Modules.LocalizedResource;

namespace No1.FaraBank.Api.Modules.Currency;

public record CurrencyProtectedPortable(long ID, Guid GlobalID, bool Enabled, string Key, string Symbol, string Flag, string LocalizedName, int OrderIndex, LocalizedResourceProtectedPortable[] Resources);