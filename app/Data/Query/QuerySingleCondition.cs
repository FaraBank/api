namespace No1.FaraBank.Api.Data.Query;

internal record QuerySingleCondition(string PropertyName, PropertyConditionOperators Operator, params object[] Values) : IQueryPart
{
	string IQueryPart.Query { get => Query(); }

	private string Query() => PropertyConditionOperatorAttribute.GetQuery(Operator).Replace("{property}", PropertyName);
}