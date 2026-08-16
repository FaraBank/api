using DynamicExpresso;
using No1.Commons.Exceptions;
using No1.Commons.Utility;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Shared;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Security.Expression;

public partial class AuthorizationExpressionEvaluatorService(
	IServiceProvider serviceProvider,
	ILogger<AuthorizationExpressionEvaluatorService> logger,
	ILoggedInUserContract loggedInUserContract
) : IAuthorizationExpressionEvaluatorContract
{
	private readonly ConcurrentDictionary<string, CompiledExpression> cache = new();

	bool IAuthorizationExpressionEvaluatorContract.Evaluate(
		string expression,
		IDictionary<string, object?>? arguments,
		ParameterInfo[]? methodParams
	) {
		string cacheKey = expression.GetHashCode().ToString();

		LoggedInUser? user = loggedInUserContract.GetLoggedInUser();
		if (user == null) {
			return false;
		}

		CompiledExpression compiled = cache.GetOrAdd(cacheKey, TryThrow(() => Compile(expression, user, arguments, methodParams), x => LogEvaluationFailed(logger, expression, x)));

		try {
			return (bool?)Invoke(compiled, user, serviceProvider, arguments) ?? false;
		} catch (Exception ex) {
			LogEvaluationFailed(logger, expression, ex);
			throw new InvalidOperationException($"Failed to evaluate authorization expression '{expression}'.", ex);
		}
	}

	[LoggerMessage(LogLevel.Warning, "Authorization expression `{expression}` evaluation failed.")]
	internal static partial void LogEvaluationFailed(ILogger logger, string expression, Exception exception);

	private static CompiledExpression Compile(
		string expression,
		object currentUser,
		IDictionary<string, object?>? arguments = null,
		ParameterInfo[]? methodParams = null
	) {
		Interpreter interpreter = new();
		List<Binding> bindings = new();
		List<Parameter> dynParams = new();

		// Bind action arguments by their declared types.
		if (methodParams.IsUsable() && arguments.IsUsable()) {
			string[] argKeys = arguments.Keys.ToArray();
			foreach (string key in argKeys) {
				Type declaredType = methodParams.First(p => p.Name == key).ParameterType;
				dynParams.Add(new Parameter(key, declaredType));
				bindings.Add(new Binding(BindingKind.ActionArgument, key, declaredType));
			}
		}

		// Bind "User".
		dynParams.Add(new Parameter("User", currentUser.GetType()));
		bindings.Add(new Binding(BindingKind.User, "User", currentUser.GetType()));

		// Bind @Service tokens.
		foreach (Match m in ServiceTokenRegex().Matches(expression)) {
			string typeName = m.Groups[1].Value;
			if (bindings.Any(b => b.Kind == BindingKind.Service && b.Name == typeName)) {
				continue;
			}

			Type serviceType = TypeUtility.ResolveType(typeName) ?? throw new InvalidOperationException($"Could not resolve type '{typeName}'");

			dynParams.Add(new Parameter(typeName, serviceType));
			bindings.Add(new Binding(BindingKind.Service, typeName, serviceType));
		}

		// DynamicExpresso doesn't support '@' prefix identifiers; strip it before parsing.
		string cleanedExpression = ServiceTokenRegex().Replace(expression, m => m.Groups[1].Value);

		Lambda? lambda = interpreter.Parse(cleanedExpression, [.. dynParams,]);
		return new CompiledExpression(lambda, bindings);
	}

	private static object? Invoke(
		CompiledExpression compiled,
		object currentUser,
		IServiceProvider serviceProvider,
		IDictionary<string, object?>? arguments
	) {
		object?[] args = new object?[compiled.Bindings.Count];
		for (int i = 0; i < compiled.Bindings.Count; i++) {
			Binding binding = compiled.Bindings[i];
			args[i] = binding.Kind switch {
				BindingKind.ActionArgument => NullExpressionException.Valuable(arguments)[binding.Name],
				BindingKind.User => currentUser,
				BindingKind.Service => serviceProvider.GetService(binding.Type) ?? throw new InvalidOperationException($"Could not resolve service '{binding.Name}'"),
				_ => throw new InvalidOperationException("Unknown binding kind."),
			};
		}

		return compiled.Lambda.Invoke(args);
	}

	[GeneratedRegex(@"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ServiceTokenRegex();
}