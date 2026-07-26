namespace No1.FaraBank.Api.Data.Query;

public enum ComparableFilterEqualityTypes
{
	/// <summary>
	/// مقدار مورد بررسی باید مساوی یا بزرگتر از حد پایین و کوچکتر از حد بالا باشد.
	/// </summary>
	Min = 0,

	/// <summary>
	/// مقدار مورد بررسی باید بزرگتر از حد پایین و کوچکتر یا مساوی حد بالا باشد.
	/// </summary>
	Max = 1,

	/// <summary>
	/// مقدار مورد بررسی باید بزرگتر از حد پایین و کوچکتر از حد بالا باشد.
	/// </summary>
	None = 2,

	/// <summary>
	/// مقدار مورد بررسی باید بزرگتر یا مساوی حد پایین و کوچکتر یا مساوی حد بالا باشد.
	/// </summary>
	Both = 3,
}