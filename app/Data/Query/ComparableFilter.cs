using FluentNHibernate.Conventions;

namespace No1.FaraBank.Api.Data.Query;

public class ComparableFilter<T> : IPropertyFilter
	where T : notnull, IComparable, IComparable<T>
{
	public ComparableFilter() {
	}

	public ComparableFilter(T? exact, CompareWithValueOperators onProvidedValue = CompareWithValueOperators.Equal) {
		if (exact.HasValue()) {
			Exact = new ExactValue<T>(exact, onProvidedValue);
		}
	}

	public ComparableFilter(CompareWithoutValueOperators onEmptyValue) {
		Exact = new ExactValue<T>(default, CompareWithValueOperators.Equal, onEmptyValue);
	}

	public ComparableFilter(BorderValue<T>? min, BorderValue<T>? max) {
		Min = min;
		Max = max;
	}

	public ExactValue<T>? Exact { get; set; }

	public BorderValue<T>? Min { get; set; }

	public BorderValue<T>? Max { get; set; }

	public IList<T> Any { get; } = [];

	public IList<T> None { get; } = [];

	IQueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		List<IQueryPart> queryParts = new();
		if (Any.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.In, Any.Select(x => (object)x)));
		}

		if (None.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.NotIn, None.Select(x => (object)x)));
		}

		if (Exact.HasValue() && Exact.QueryPart(propertyName) is { } qp) {
			queryParts.Add(qp);
		}

		if (Min.HasValue()) {
			PropertyConditionOperators op = Min.Included ? PropertyConditionOperators.GreatorThanOrEqual : PropertyConditionOperators.GreatorThan;
			queryParts.Add(new QuerySingleCondition(propertyName, op, Min));
		}

		if (Max.HasValue()) {
			PropertyConditionOperators op = Max.Included ? PropertyConditionOperators.LessThanOrEquel : PropertyConditionOperators.LessThan;
			queryParts.Add(new QuerySingleCondition(propertyName, op, Max));
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		string queryString = string.Join(" and ", queryParts.Select(x => x.Query));
		object[] values = queryParts.SelectMany(x => x.Values).ToArray();

		return new ParameterizedValuedQuery(queryString, values);
	}
}