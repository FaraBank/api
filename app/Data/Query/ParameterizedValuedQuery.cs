namespace No1.FaraBank.Api.Data.Query;

public record ParameterizedValuedQuery(string Query, params object[] Values) : IQueryPart;