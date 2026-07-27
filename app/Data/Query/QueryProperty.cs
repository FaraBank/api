namespace No1.FaraBank.Api.Data.Query;

public record QueryProperty(string PropertyName, PropertyConditionOperators Operator, IEnumerable<object> Values)
{
	public string Query() => PropertyConditionOperatorAttribute.GetQuery(Operator).Replace("{property}", PropertyName);
}