using DynamicExpresso;
using No1.Commons.Utility;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Shared;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Security.Authz;

internal static partial class AuthorizationExpressionEvaluator
{
	private static readonly ConcurrentDictionary<string, ParsedAuthorizationExpression> ParsedExpressions = new();

	internal static bool Evaluate(
		string rawExpression,
		LoggedInUser user,
		HttpContext httpContext,
		IServiceProvider serviceProvider
	) {
		var parsed = ParsedExpressions.GetOrAdd(rawExpression, ParseExpression);
		var interpreter = new Interpreter(InterpreterOptions.Default);

		interpreter.Reference(typeof(LoggedInUser));
		interpreter.Reference(typeof(Enumerable));
		interpreter.SetVariable("User", user);

		foreach (var serviceName in parsed.ServiceNames) {
			var service = ResolveService(serviceProvider, serviceName);
			interpreter.Reference(service.GetType());
			Type? interfaceType = TypeUtility.ResolveType(serviceName);
			interpreter.SetVariable(serviceName, service, interfaceType);
		}

		foreach (var parameterName in parsed.ParameterNames) {
			var value = ResolveParameter(httpContext, parameterName);
			if (value != null) {
				interpreter.Reference(value.GetType());
			}

			interpreter.SetVariable(parameterName, value, value?.GetType() ?? typeof(object));
		}

		var result = interpreter.Eval<bool>(parsed.ProcessedExpression);
		return result;
	}

	private static ParsedAuthorizationExpression ParseExpression(string rawExpression) {
		var serviceNames = new List<string>();
		var parameterNames = new List<string>();

		var processed = ServiceTokenRegex().Replace(rawExpression, match => {
			serviceNames.Add(match.Groups[1].Value);
			return match.Groups[1].Value;
		});

		processed = ParameterTokenRegex().Replace(processed, match => {
			parameterNames.Add(match.Groups[1].Value);
			return match.Groups[1].Value;
		});

		return new ParsedAuthorizationExpression(processed, serviceNames, parameterNames);
	}

	private static object ResolveService(IServiceProvider serviceProvider, string serviceName) {
		var serviceType = FindServiceType(serviceName)
			?? throw new InvalidOperationException($"Service type '{serviceName}' was not found.");

		return serviceProvider.GetRequiredService(serviceType);
	}

	private static Type? FindServiceType(string serviceName) {
		foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
			Type[] types;
			try {
				types = assembly.GetTypes();
			} catch (ReflectionTypeLoadException exception) {
				types = exception.Types.Where(type => type != null).Cast<Type>().ToArray();
			}

			var match = types.FirstOrDefault(type =>
				type.IsInterface
				&& (type.Name.Equals(serviceName, StringComparison.Ordinal)
					|| type.FullName?.Equals(serviceName, StringComparison.Ordinal) == true));

			if (match != null) {
				return match;
			}
		}

		return Type.GetType(serviceName, throwOnError: false, ignoreCase: false);
	}

	private static object? ResolveParameter(HttpContext httpContext, string parameterName) {
		if (httpContext.Request.RouteValues.TryGetValue(parameterName, out var routeValue)) {
			return ConvertParameter(routeValue);
		}

		if (httpContext.Request.Query.TryGetValue(parameterName, out var queryValue)) {
			return ConvertParameter(queryValue.ToString());
		}

		return null;
	}

	private static object? ConvertParameter(object? value) {
		if (value is null) {
			return null;
		}

		if (value is not string text) {
			return value;
		}

		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var longValue)) {
			return longValue;
		}

		if (Guid.TryParse(text, out var guidValue)) {
			return guidValue;
		}

		if (bool.TryParse(text, out var boolValue)) {
			return boolValue;
		}

		return text;
	}

	[GeneratedRegex(@"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ServiceTokenRegex();

	[GeneratedRegex(@"\$([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ParameterTokenRegex();
}