using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.No1Commons;

public static class StringUtility
{
	[return: NotNull]
	public static string StripEnd(this string value, string removing) {
		ArgumentException.ThrowIfNullOrWhiteSpace(value);
		ArgumentException.ThrowIfNullOrWhiteSpace(removing);
		if (value.EndsWith(removing)) {
			return value[..^removing.Length];
		} else {
			return value;
		}
	}
}