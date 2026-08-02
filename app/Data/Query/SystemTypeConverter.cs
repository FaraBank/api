namespace No1.FaraBank.Api.Data.Query;

using No1.Commons.Utility;
using System;
using System.ComponentModel;

public sealed class SystemTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

	public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType) => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

	public override object? ConvertFrom(ITypeDescriptorContext? context, System.Globalization.CultureInfo? culture, object value) {
		if (value is string s) {
			return TypeUtility.ResolveType(s) ?? throw new BadHttpRequestException($"Value `{s}` is not a valid type.");
		}

		return base.ConvertFrom(context, culture, value);
	}

	public override object? ConvertTo(ITypeDescriptorContext? context, System.Globalization.CultureInfo? culture, object? value, Type destinationType) {
		if (destinationType == typeof(string) && value is Type t) {
			return t.FullName;
		}

		return base.ConvertTo(context, culture, value, destinationType);
	}
}