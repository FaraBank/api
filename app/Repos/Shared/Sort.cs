namespace No1.FaraBank.Api.Repos;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <param name="Property"></param>
/// <param name="SortDirection"></param>
public record class Sort<TEntity>(Func<TEntity> Property, SortDirection SortDirection)
{

}
