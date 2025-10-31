namespace No1.FaraBank.Api.Repos;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <param name="Index"></param>
/// <param name="Size"></param>
/// <param name="Sorts"></param>
public record class Pagination<TEntity>(int Index, int Size, IList<Sort<TEntity>> Sorts)
{
    /// <summary>
    /// 
    /// </summary>
    public int StartRowIndex => Math.Max((Index - 1), 0) * Size;
}
