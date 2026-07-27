using FluentNHibernate.Conventions;

namespace No1.FaraBank.Api.Data.Query;

public class EnumFilter<TEnum> : IPropertyFilter
where TEnum : Enum
{
	public EnumFilter() {
	}

	public EnumFilter(TEnum? exact, CompareOperatorsOnProvidedValue onProvidedValue = CompareOperatorsOnProvidedValue.Equal, CompareOperatorsOnEmptyValue? onEmptyValue = null)
		: this() {
		this.Exact = new ExactValue<TEnum>(exact, onProvidedValue, onEmptyValue);
	}

	public EnumFilter(RangeBorderValue<TEnum>? min, RangeBorderValue<TEnum>? max)
		: this() {
		this.Min = min;
		this.Max = max;
	}

	public RangeBorderValue<TEnum>? Min { get; set; }

	public RangeBorderValue<TEnum>? Max { get; set; }

	public ExactValue<TEnum>? Exact { get; set; }

	public IList<TEnum> Any { get; } = [];

	public IList<TEnum> None { get; } = [];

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