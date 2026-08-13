using DynamicExpresso;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using No1.Commons.Utility;
using No1.FaraBank.Api.Shared;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Security.Expression;

public static partial class AuthorizationExpressionExecuter
{
	private static readonly ConcurrentDictionary<string, CompiledExpression> Cache = new();

	public static bool Execute(ILogger logger, string expression, List<string> argKeys, ParameterInfo[] methodParams, LoggedInUser user, IDictionary<string, object?> arguments, IServiceProvider serviceProvider) {
		string cacheKey = expression.GetHashCode().ToString();
		var compiled = Cache.GetOrAdd(cacheKey, TryThrow(() => Compile(expression, methodParams, argKeys, user), x => LogEvaluationFailed(logger, expression, x)));

		try {
			return (bool?)Invoke(compiled, arguments, serviceProvider, user) ?? false;
		} catch (Exception ex) {
			LogEvaluationFailed(logger, expression, ex);
			throw new InvalidOperationException($"Failed to evaluate authorization expression '{expression}'.", ex);
		}
	}

	private static CompiledExpression Compile(
		string expression,
		ParameterInfo[] methodParams,
		List<string> argKeys,
		object currentUser
	) {
		var interpreter = new Interpreter();
		var bindings = new List<Binding>();
		var dynParams = new List<Parameter>();

		// Bind action arguments by their declared types.
		foreach (var key in argKeys) {
			var declaredType = methodParams.First(p => p.Name == key).ParameterType;
			dynParams.Add(new Parameter(key, declaredType));
			bindings.Add(new Binding(BindingKind.ActionArgument, key, declaredType));
		}

		// Bind "User".
		dynParams.Add(new Parameter("User", currentUser.GetType()));
		bindings.Add(new Binding(BindingKind.User, "User", currentUser.GetType()));

		// Bind @Service tokens.
		foreach (Match m in ServiceTokenRegex().Matches(expression)) {
			var typeName = m.Groups[1].Value;
			if (bindings.Any(b => b.Kind == BindingKind.Service && b.Name == typeName)) {
				continue;
			}

			var serviceType = TypeUtility.ResolveType(typeName) ?? throw new InvalidOperationException($"Could not resolve type '{typeName}'");

			dynParams.Add(new Parameter(typeName, serviceType));
			bindings.Add(new Binding(BindingKind.Service, typeName, serviceType));
		}

		// DynamicExpresso doesn't support '@' prefix identifiers; strip it before parsing.
		var cleanedExpression = ServiceTokenRegex().Replace(expression, m => m.Groups[1].Value);

		var lambda = interpreter.Parse(cleanedExpression, [.. dynParams]);
		return new CompiledExpression(lambda, bindings);
	}

	private static object? Invoke(CompiledExpression compiled, IDictionary<string, object?> arguments, IServiceProvider serviceProvider, object currentUser) {
		var args = new object?[compiled.Bindings.Count];
		for (int i = 0; i < compiled.Bindings.Count; i++) {
			var binding = compiled.Bindings[i];
			args[i] = binding.Kind switch {
				BindingKind.ActionArgument => arguments[binding.Name],
				BindingKind.User => currentUser,
				BindingKind.Service => serviceProvider.GetService(binding.Type) ?? throw new InvalidOperationException($"Could not resolve service '{binding.Name}'"),
				_ => throw new InvalidOperationException("Unknown binding kind."),
			};
		}

		return compiled.Lambda.Invoke(args);
	}

	[GeneratedRegex(@"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ServiceTokenRegex();

	[LoggerMessage(Level = LogLevel.Information, Message = $"Start filter {nameof(AuthorizationExpressionFilter)} for url {{url}}")]
	private static partial void LogStartExecuting(ILogger logger, string url);

	[LoggerMessage(LogLevel.Warning, "Authorization expression `{expression}` evaluation failed.")]
	private static partial void LogEvaluationFailed(ILogger logger, string expression, Exception exception);
}