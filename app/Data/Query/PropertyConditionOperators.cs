namespace No1.FaraBank.Api.Data.Query;

internal enum PropertyConditionOperators
{
	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} = ?")]
	Equal = 0,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} < ?")]
	LessThan = 1,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} <= ?")]
	LessThanOrEquel = 2,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} > ?")]
	GreatorThan = 3,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} >= ?")]
	GreatorThanOrEqual = 4,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} <> ?")]
	NotEqual = 5,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} LIKE ?")]
	Like = 6,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} IS NULL")]
	IsNull = 7,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} IS NOT NULL")]
	IsNotNull = 8,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("? in elements({alias}.{property})")]
	Contains = 9,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} in (?)")]
	In = 10,

	/// <summary>
	///     .
	/// </summary>
	[PropertyConditionOperator("{alias}.{property} not in (?)")]
	NotIn = 11,
}