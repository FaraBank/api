namespace No1.FaraBank.Api.Data.Query;

public record ExactValue<T>(T? Value = default, CompareWithValueOperators OnProvided = CompareWithValueOperators.Equal, CompareWithoutValueOperators? OnEmpty = null)
where T : notnull
{
	internal QuerySingleCondition? QueryPart(string propertyName) {
		if (Value.HasValue()) {
			return new QuerySingleCondition(propertyName, QueryUtility.GetPropertyConditionOperators(OnProvided), [Value]);
		} else if (OnEmpty.HasValue) {
			return new QuerySingleCondition(propertyName, QueryUtility.GetPropertyConditionOperators(OnEmpty.Value), []);
		} else {
			return null;
		}
	}
}