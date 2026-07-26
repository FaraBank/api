namespace No1.FaraBank.Api.Data.Query;

public class EnumFilter<TEnum> : IFilterPart
where TEnum : struct, Enum
{
	public EnumFilter() {
	}

	public EnumFilter(TEnum? exact, PropertyValueConditionModes mode = PropertyValueConditionModes.ProvidedValueOrIgnore, PropertyConditionOperators op = PropertyConditionOperators.Equal)
		: this() {
		this.Exact = exact;
		this.Mode = mode;
		this.Operator = op;
	}

	public EnumFilter(TEnum? min, TEnum? max)
		: this() {
		this.Min = min;
		this.Max = max;
	}

	public EnumFilter(TEnum? min, TEnum? max, TEnum exact)
		: this() {
		this.Min = min;
		this.Max = max;
		this.Exact = exact;
	}

	public TEnum? Min { get; set; }

	public TEnum? Max { get; set; }

	public TEnum? Exact { get; set; }

	public IList<TEnum> Any { get; } = [];

	public IList<TEnum> None { get; } = [];

	public PropertyValueConditionModes Mode { get; set; }

	public PropertyConditionOperators Operator { get; set; }

	public ComparableFilterEqualityTypes EqualityType { get; set; }

	bool IFilterPart.IsUsable() {
		if (this.Exact.HasValue) {
			return true;
		}

		if (this.Max.HasValue) {
			return true;
		}

		if (this.Min.HasValue) {
			return true;
		}

		switch (this.Mode) {
			case PropertyValueConditionModes.ProvidedValueOrNull:
			case PropertyValueConditionModes.ProvidedValueOrHavingValue:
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
}