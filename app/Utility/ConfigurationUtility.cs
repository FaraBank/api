using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Logging;

namespace No1.FaraBank.Api.Utility;

internal static class ConfigurationUtility
{
	internal static T GetOptionalConfig<T>() => new ConfigurationBuilder()
			.AddJsonFile("appsettings.json", optional: true)
			.AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true)
			.AddEnvironmentVariables()
			.Build()
			.GetSection(typeof(T).Name)
			.Get<T>()!;

	internal static T GetNeededConfig<T>() => GetOptionalConfig<T>() ?? throw new ConfigurationException<T>();
}