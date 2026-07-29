namespace No1.FaraBank.Api.Data.Query;

using System.ComponentModel;
using System.Globalization;

public sealed class EntityTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) {
		return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
	}

	public override object? ConvertFrom(
		ITypeDescriptorContext? context,
		CultureInfo? culture,
		object value) {
		if (value is string s && long.TryParse(s, out var id)) {
			// The actual entity loading is still done by your ModelBinder.
			return id;
		}

		return base.ConvertFrom(context, culture, value);
	}
}