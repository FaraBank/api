namespace No1.FaraBank.Api.Data.Query;

public record QueryPart(string QueryText, IEnumerable<object> Values);