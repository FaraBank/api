namespace No1.FaraBank.Api.Data.Query;

public interface IPropertyFilter
{
	IQueryPart? BuildQuery(string propertyName);
}