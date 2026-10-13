namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyEntity : EntityBase
{
	public string Key { get; set; } = string.Empty;

	public string Symbol { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public int OrderIndex { get; set; }
}