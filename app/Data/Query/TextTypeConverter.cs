using No1.Commons.Utility;
using System.ComponentModel;
using System.Globalization;

namespace No1.FaraBank.Api.Data.Query;

public sealed class TextTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) {
		return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
	}

	public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType) {
		return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
	}

	public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) {
		if (value is string s) {
			return TypeUtility.ResolveType(s) ?? throw new BadHttpRequestException($"Value `{s}` is not a valid type.");
		}

		return base.ConvertFrom(context, culture, value);
	}

	public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType) {
		if (destinationType == typeof(string) && value is Type t) {
			return t.FullName;
		}

		return base.ConvertTo(context, culture, value, destinationType);
	}
}