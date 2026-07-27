namespace No1.FaraBank.Api.Data.Query;

public record ExactValue<T>(T? Exact = default, CompareOperatorsOnProvidedValue OnProvidedValue = CompareOperatorsOnProvidedValue.Equal, CompareOperatorsOnEmptyValue? OnEmptyValue = null)
where T : notnull
{
	internal QueryProperty? QueryPart(string propertyName) {
		if (Exact.HasValue()) {
			return new QueryProperty(propertyName, QueryUtility.GetPropertyConditionOperators(OnProvidedValue), [Exact]);
		} else if (OnEmptyValue.HasValue) {
			return new QueryProperty(propertyName, QueryUtility.GetPropertyConditionOperators(OnEmptyValue.Value), []);
		} else {
			return null;
		}
	}
}