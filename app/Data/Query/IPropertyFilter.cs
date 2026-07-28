namespace No1.FaraBank.Api.Data.Query;

public interface IPropertyFilter
{
	ParameterizedValuedQuery? BuildQuery(string propertyName);
}