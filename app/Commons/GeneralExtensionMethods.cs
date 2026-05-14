using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.Commons;

public static class GeneralExtensionMethods
{
	public static bool HasValue([NotNullWhen(true)] this object? obj) => obj != null;
}