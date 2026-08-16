namespace No1.FaraBank.Api.Data.Query;

public interface IQueryPart
{
	string Query { get; }

	object[] Values { get; }
}