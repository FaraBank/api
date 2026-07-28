namespace No1.FaraBank.Api.Data.Query;

public record ParameterizedValuedQuery(string Text, IEnumerable<object> Values);