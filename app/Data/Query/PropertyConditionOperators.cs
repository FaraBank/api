namespace No1.FaraBank.Api.Data.Query;

public enum PropertyConditionOperators
{
	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} = ?", NeedsValue = true)]
	Equal = 0,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} < ?", NeedsValue = true)]
	LessThan = 1,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} <= ?", NeedsValue = true)]
	LessThanOrEquel = 2,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} > ?", NeedsValue = true)]
	GreatorThan = 3,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} >= ?", NeedsValue = true)]
	GreatorThanOrEqual = 4,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} <> ?", NeedsValue = true)]
	NotEqual = 5,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} LIKE ?", NeedsValue = true)]
	Like = 6,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} IS NULL", NeedsValue = false)]
	IsNull = 7,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} IS NOT NULL", NeedsValue = false)]
	IsNotNull = 8,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "? in elements({alias}.{property})", NeedsValue = true)]
	Contains = 9,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} in (?)", NeedsValue = true)]
	In = 10,

	/// <summary>
	/// .
	/// </summary>
	[PropertyConditionOperator(ConditionTemplate = "{alias}.{property} not in (?)", NeedsValue = true)]
	NotIn = 11,
}