using FluentNHibernate.Conventions;

namespace No1.FaraBank.Api.Data.Query;

public class EnumFilter<TEnum> : IPropertyFilter
where TEnum : Enum
{
	public EnumFilter() {
	}

	public EnumFilter(TEnum exact, CompareWithValueOperators onProvidedValue = CompareWithValueOperators.Equal)
		: this() {
		this.Exact = new ExactValue<TEnum>(exact, onProvidedValue, null);
	}

	public EnumFilter(CompareWithoutValueOperators onEmptyValue)
		: this() {
		this.Exact = new ExactValue<TEnum>(default, CompareWithValueOperators.Equal, onEmptyValue);
	}

	public EnumFilter(BorderValue<TEnum>? min, BorderValue<TEnum>? max)
		: this() {
		this.Min = min;
		this.Max = max;
	}

	public BorderValue<TEnum>? Min { get; set; }

	public BorderValue<TEnum>? Max { get; set; }

	public ExactValue<TEnum>? Exact { get; set; }

	public IList<TEnum> Any { get; } = [];

	public IList<TEnum> None { get; } = [];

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