namespace No1.FaraBank.Api;

public static class KotlinExtensions
{
	public static TOutput? If<TOutput, TInput>(this TInput? value, Func<TInput, TOutput> func)
	where TOutput : notnull
	where TInput : notnull {
		return value.IsUsable() ? func(value) : default;
	}
}