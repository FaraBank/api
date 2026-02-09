namespace No1.FaraBank.Api.Repos;

public record class Sort<TEntity>(Func<TEntity> Property, SortDirection SortDirection);
