namespace No1.FaraBank.Api.Data.Query;

internal record QuerySingleCondition(string PropertyName, PropertyConditionOperators Operator, IEnumerable<object> Values)
{
	public string Query() => PropertyConditionOperatorAttribute.GetQuery(Operator).Replace("{property}", PropertyName);
}