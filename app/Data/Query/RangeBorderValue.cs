namespace No1.FaraBank.Api.Data.Query;

#pragma warning disable SA1127 // Generic type constraints should be on their own line
public record RangeBorderValue<T>(T Value, bool IncludeValue) where T : IComparable;
#pragma warning restore SA1127 // Generic type constraints should be on their own line