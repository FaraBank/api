namespace No1.FaraBank.Api.Repos.Shared;

public record class Sort<TEntity>(Func<TEntity> Property, SortDirection SortDirection);