namespace No1.FaraBank.Api.Data.Query;

public class ExactValue<T>
where T : notnull
{
	public ExactValue() {
	}

	public ExactValue(T? value, CompareWithValueOperators onProvided = CompareWithValueOperators.Equal, CompareWithoutValueOperators? onEmpty = null) {
		this.Value = value;
		this.OnProvided = onProvided;
		this.OnEmpty = onEmpty;
	}

	public T? Value { get; set; } = default;

	public CompareWithValueOperators OnProvided { get; set; } = CompareWithValueOperators.Equal;

	public CompareWithoutValueOperators? OnEmpty { get; set; } = null;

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