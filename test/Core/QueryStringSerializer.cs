using Microsoft.AspNetCore.WebUtilities;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace test.Core;

public static class QueryStringSerializer
{
	public static string Serialize(object? obj) {
		if (obj is null) {
			return string.Empty;
		}

		List<KeyValuePair<string, string?>> values = new();
		AddValues(values, null, obj);
		return QueryHelpers.AddQueryString(string.Empty, values).TrimStart('?');
	}

	private static void AddValues(ICollection<KeyValuePair<string, string?>> values, string? prefix, object? value) {
		if (value is null) {
			return;
		}

		Type type = Nullable.GetUnderlyingType(value.GetType()) ?? value.GetType();
		TypeConverter converter = TypeDescriptor.GetConverter(type);

		if (converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string))) {
			values.Add(new KeyValuePair<string, string?>(prefix!, converter.ConvertToInvariantString(value)));
			return;
		}

		if (value is IEnumerable enumerable && value is not string) {
			int index = 0;
			foreach (object? item in enumerable) {
				AddValues(values, $"{prefix}[{index++}]", item);
			}

			return;
		}

		foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)) {
			if (!property.CanRead) {
				continue;
			}

			object? propertyValue = property.GetValue(value);
			if (propertyValue is null) {
				continue;
			}

			AddValues(values, prefix is null ? property.Name : $"{prefix}.{property.Name}", propertyValue);
		}
	}
}