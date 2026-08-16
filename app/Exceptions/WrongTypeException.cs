using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.Exceptions;

public class WrongTypeException<TExpected>(object? actual) : Exception($"Value expected to be of type {typeof(TExpected).Name}, but is {actual?.GetType()?.Name.Otherwise("NULL")}")
	where TExpected : class
{
	[return: NotNull]
	public static TExpected As(Func<object?> func) {
		object? reult = func();
		return reult as TExpected ?? throw new WrongTypeException<TExpected>(reult);
	}
}