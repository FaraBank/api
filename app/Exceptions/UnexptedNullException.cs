using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace No1.FaraBank.Api.Exceptions;

public class UnexptedNullException(string? message = null) : Exception(message)
{
	[return: NotNull]
	public static T Get<T>(Func<T> func, [CallerArgumentExpression(nameof(func))] string expression = "") {
		return func() ?? throw new UnexptedNullException($"{expression} returned NULL");
	}
}