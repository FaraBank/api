namespace No1.FaraBank.Api.Data.Query;

public record BorderValue<T>(T Value, bool Included) where T : IComparable;