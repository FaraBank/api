namespace No1.FaraBank.Api.Data.Query;

public class ExactValue<T>
	where T : notnull
{
	public ExactValue() {
	}

	public ExactValue(T? value, CompareWithValueOperators onProvided = CompareWithValueOperators.Equal, CompareWithoutValueOperators? onEmpty = null) {
		Value = value;
		OnProvided = onProvided;
		OnEmpty = onEmpty;
	}

	public T? Value { get; set; }

	public CompareWithValueOperators OnProvided { get; set; } = CompareWithValueOperators.Equal;

	public CompareWithoutValueOperators? OnEmpty { get; set; }

	internal QuerySingleCondition? QueryPart(string propertyName) {
		if (Value.HasValue()) {
			return new QuerySingleCondition(propertyName, QueryUtility.GetPropertyConditionOperators(OnProvided), Value);
		}

		if (OnEmpty.HasValue) {
			return new QuerySingleCondition(propertyName, QueryUtility.GetPropertyConditionOperators(OnEmpty.Value));
		}

		return null;
	}
}