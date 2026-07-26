using No1.FaraBank.Api.Models.Core;
using System.Linq.Expressions;

namespace No1.FaraBank.Api.Data.Query;

public class ComparableFilter<T> : IFilterPart
	where T : struct, IComparable, IComparable<T>
{
	public ComparableFilter() {
	}

	public ComparableFilter(T? exact, PropertyValueConditionModes mode = PropertyValueConditionModes.ProvidedValueOrIgnore, PropertyConditionOperators op = PropertyConditionOperators.Equal)
		: this() {
		this.Exact = exact;
		this.Mode = mode;
		this.Operator = op;
	}

	public ComparableFilter(T? min, T? max)
		: this() {
		this.Min = min;
		this.Max = max;
	}

	public ComparableFilter(T? min, T? max, T exact)
		: this() {
		this.Min = min;
		this.Max = max;
		this.Exact = exact;
	}

	public T? Min { get; set; }

	public T? Max { get; set; }

	public T? Exact { get; set; }

	public IList<T> Any { get; } = [];

	public IList<T> None { get; } = [];

	public PropertyValueConditionModes Mode { get; set; }

	public PropertyConditionOperators Operator { get; set; }

	public ComparableFilterEqualityTypes EqualityType { get; set; } = ComparableFilterEqualityTypes.Min;

	public bool IsUsable() {
		if (this.Exact.HasValue) {
			return true;
		}

		if (this.Max.HasValue) {
			return true;
		}

		if (this.Min.HasValue) {
			return true;
		}

		switch (Mode) {
			case PropertyValueConditionModes.ProvidedValueOrNull:
			case PropertyValueConditionModes.ProvidedValueOrHavingValue:
			case PropertyValueConditionModes.ProvidedConditionsOrFull:
			case PropertyValueConditionModes.ProvidedConditionsOrNull:
				return true;
			case PropertyValueConditionModes.ProvidedValueOrIgnore:
			default:
				break;
		}

		if (this.Any.IsUsable()) {
			return true;
		}

		if (this.None.IsUsable()) {
			return true;
		}

		return false;
	}

	public void GenerateCondition<EntityType>(Expression<Func<EntityType, object>> property, MixedCondition mixed, string alias, string propertyPrefix, string propertySuffix)
		where EntityType : EntityBase {
		this.Condition(property, mixed, alias, propertyPrefix, propertySuffix);
	}
}