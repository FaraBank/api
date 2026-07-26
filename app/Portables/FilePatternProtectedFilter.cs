using No1.FaraBank.Api.Data.Query;

namespace No1.FaraBank.Api.Portables;

public record FilePatternProtectedFilter(ComparableFilter<long> IDs, ComparableFilter<Guid> GlobalIDs);