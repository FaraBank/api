using No1.Commons.Exceptions;

namespace No1.FaraBank.Api;

public static class ServiceUtility
{
	public static T GetNeededService<T>(this IServiceProvider serviceProvider)
	where T : notnull {
		return NullExpressionException.Exec(() => serviceProvider.GetRequiredService<T>());
	}
}