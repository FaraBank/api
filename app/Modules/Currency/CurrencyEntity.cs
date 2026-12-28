using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;

namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyEntity : EntityBase
{
	[TextLength(Length = FieldLengths.CurrencyKey)]
	public virtual string Key { get; set; } = string.Empty;

	public virtual bool Enabled { get; set; } = true;

	[TextLength(Length = FieldLengths.CurrencyFlag)]
	public virtual string Flag { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.CurrencySymbol)]
	public virtual string Symbol { get; set; } = string.Empty;

	public virtual int OrderIndex { get; set; }
}