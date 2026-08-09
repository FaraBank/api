using FluentNHibernate.Conventions;

namespace No1.FaraBank.Api.Data.Query;

public class ComparableFilter<T> : IPropertyFilter
	where T : notnull, IComparable, IComparable<T>
{
	public ComparableFilter() {
	}

	public ComparableFilter(T? exact, CompareWithValueOperators onProvidedValue = CompareWithValueOperators.Equal) {
		if (exact.HasValue()) {
			this.Exact = new ExactValue<T>(exact, onProvidedValue, null);
		}
	}

	public ComparableFilter(CompareWithoutValueOperators onEmptyValue) {
		this.Exact = new ExactValue<T>(default, CompareWithValueOperators.Equal, onEmptyValue);
	}

	public ComparableFilter(BorderValue<T>? min, BorderValue<T>? max) {
		this.Min = min;
		this.Max = max;
	}

	public ExactValue<T>? Exact { get; set; }

	public BorderValue<T>? Min { get; set; }

	public BorderValue<T>? Max { get; set; }

	public IList<T> Any { get; } = [];

	public IList<T> None { get; } = [];

	IQueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		var queryParts = new List<IQueryPart>();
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
			var op = Min.Included ? PropertyConditionOperators.GreatorThanOrEqual : PropertyConditionOperators.GreatorThan;
			queryParts.Add(new QuerySingleCondition(propertyName, op, [Min]));
		}

		if (Max.HasValue()) {
			var op = Max.Included ? PropertyConditionOperators.LessThanOrEquel : PropertyConditionOperators.LessThan;
			queryParts.Add(new QuerySingleCondition(propertyName, op, [Max]));
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		var queryString = string.Join(" and ", queryParts.Select(x => x.Query));
		var values = queryParts.SelectMany(x => x.Values).ToArray();

		return new ParameterizedValuedQuery(queryString, values);
	}
}