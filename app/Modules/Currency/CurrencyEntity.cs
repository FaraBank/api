namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyEntity : EntityBase
{
	public virtual string Key { get; set; } = string.Empty;

	public virtual bool Enabled { get; set; } = true;

	public virtual string Flag { get; set; } = string.Empty;

	public virtual string Symbol { get; set; } = string.Empty;

	public virtual int OrderIndex { get; set; }
}