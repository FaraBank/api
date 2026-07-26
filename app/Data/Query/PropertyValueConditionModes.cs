namespace No1.FaraBank.Api.Data.Query;

public enum PropertyValueConditionModes
{
	/// <summary>
	/// .
	/// </summary>
	ProvidedValueOrIgnore = 0,

	/// <summary>
	/// .
	/// </summary>
	ProvidedValueOrNull = 1,

	/// <summary>
	/// .
	/// </summary>
	ProvidedValueOrHavingValue = 2,

	/// <summary>
	/// .
	/// </summary>
	ProvidedConditionsOrNull = 3,

	/// <summary>
	/// .
	/// </summary>
	ProvidedConditionsOrFull = 4,
}