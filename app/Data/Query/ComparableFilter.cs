using FluentNHibernate.Conventions;

namespace No1.FaraBank.Api.Data.Query;

public class ComparableFilter<T> : IPropertyFilter
	where T : notnull, IComparable, IComparable<T>
{
	public ComparableFilter(T? exact = default, CompareOperatorsOnProvidedValue onProvidedValue = CompareOperatorsOnProvidedValue.Equal, CompareOperatorsOnEmptyValue? onEmptyValue = null) {
		this.Exact = new ExactValue<T>(exact, onProvidedValue, onEmptyValue);
	}

	public ComparableFilter(RangeBorderValue<T>? min, RangeBorderValue<T>? max) {
		this.Min = min;
		this.Max = max;
	}

	public ExactValue<T>? Exact { get; set; }

	public RangeBorderValue<T>? Min { get; set; }

	public RangeBorderValue<T>? Max { get; set; }

	public IList<T> Any { get; } = [];

	public IList<T> None { get; } = [];

	QueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		var queryParts = new List<QueryProperty>();
		if (Any.IsUsable()) {
			queryParts.Add(new QueryProperty(propertyName, PropertyConditionOperators.In, Any.Select(x => (object)x)));
		}

		if (None.IsUsable()) {
			queryParts.Add(new QueryProperty(propertyName, PropertyConditionOperators.NotIn, None.Select(x => (object)x)));
		}

		if (Exact.HasValue() && Exact.QueryPart(propertyName) is { } qp) {
			queryParts.Add(qp);
		}

		if (Min.HasValue()) {
			var op = Min.IncludeValue ? PropertyConditionOperators.GreatorThanOrEqual : PropertyConditionOperators.GreatorThan;
			queryParts.Add(new QueryProperty(propertyName, op, [Min]));
		}

		if (Max.HasValue()) {
			var op = Max.IncludeValue ? PropertyConditionOperators.LessThanOrEquel : PropertyConditionOperators.LessThan;
			queryParts.Add(new QueryProperty(propertyName, op, [Max]));
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		var queryString = string.Join(" and ", queryParts.Select(x => x.Query()));
		var values = queryParts.SelectMany(x => x.Values);

		return new(queryString, values);
	}
}