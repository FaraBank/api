namespace test.Core;

using Microsoft.AspNetCore.WebUtilities;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

public static class QueryStringSerializer
{
	public static string Serialize(object? obj) {
		if (obj is null) {
			return string.Empty;
		}

		var values = new List<KeyValuePair<string, string?>>();
		AddValues(values, null, obj);
		return QueryHelpers.AddQueryString(string.Empty, values).TrimStart('?');
	}

	private static void AddValues(ICollection<KeyValuePair<string, string?>> values, string? prefix, object? value) {
		if (value is null) {
			return;
		}

		var type = Nullable.GetUnderlyingType(value.GetType()) ?? value.GetType();
		var converter = TypeDescriptor.GetConverter(type);

		if (converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string))) {
			values.Add(new(prefix!, converter.ConvertToInvariantString(value)));
			return;
		}

		if (value is IEnumerable enumerable && value is not string) {
			var index = 0;
			foreach (var item in enumerable) {
				AddValues(values, $"{prefix}[{index++}]", item);
			}

			return;
		}

		foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)) {
			if (!property.CanRead) {
				continue;
			}

			var propertyValue = property.GetValue(value);
			if (propertyValue is null) {
				continue;
			}

			AddValues(values, prefix is null ? property.Name : $"{prefix}.{property.Name}", propertyValue);
		}
	}
}