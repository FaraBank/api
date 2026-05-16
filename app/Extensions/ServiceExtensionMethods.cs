using No1.FaraBank.Api.Contracts;
using NodaTime;
using System.Runtime.CompilerServices;

namespace No1.FaraBank.Api.Extensions;

public static class ServiceExtensionMethods
{
	public static Instant Now(this IClockContract clock, object? value, [CallerArgumentExpression(nameof(value))] string expression = "") {
		return clock.Now(expression);
	}
}