namespace No1.FaraBank.Api.Data.Query;

public interface IQueryPart
{
	public string Query { get; }

	public object[] Values { get; }
}