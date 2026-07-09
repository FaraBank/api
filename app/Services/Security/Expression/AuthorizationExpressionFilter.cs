using DynamicExpresso;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using No1.Commons.Utility;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;
using static No1.Commons.Utility.ExceptionUtility;

namespace No1.FaraBank.Api.Services.Security.Expression;

public sealed partial class AuthorizationExpressionFilter(ILogger<AuthorizationExpressionFilter> logger) : IAsyncActionFilter
{
	private static readonly ConcurrentDictionary<string, CompiledExpression> Cache = new();

	public async Task OnActionExecutionAsync(
		ActionExecutingContext context,
		ActionExecutionDelegate next
	) {
		LogStartExecuting(url: context.HttpContext.Request.Path);

		var controllerActionDescriptor = context.ActionDescriptor as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;
		var methodInfo = controllerActionDescriptor?.MethodInfo;
		if (methodInfo == null) {
			await next();
			return;
		}

		var attribute = methodInfo.GetCustomAttribute<AuthorizationExpressionAttribute>() ?? context.Controller.GetType().GetCustomAttribute<AuthorizationExpressionAttribute>();
		if (attribute == null) {
			await next();
			return;
		}

		if (context.HttpContext.User.Identity?.IsAuthenticated != true) {
			context.Result = new ForbidResult();
			return;
		}

		var user = LoggedInUserService.ExtractUser(context.HttpContext.User);

		string cacheKey = $"{methodInfo.DeclaringType?.FullName}.{methodInfo.Name}({string.Join(",", methodInfo.GetParameters().Select(x => x.ParameterType.Name + " " + x.Name))}";
		var argKeys = context.ActionArguments.Keys.ToList();
		var compiled = Cache.GetOrAdd(cacheKey, TryThrow(() => Compile(attribute.Expression, methodInfo, argKeys, user), x => LogEvaluationFailed(attribute.Expression, x)));

		try {
			var allowed = ((bool?)Invoke(compiled, context, user)) ?? false;

			if (!allowed) {
				context.Result = new ForbidResult();
				return;
			}
		} catch (Exception ex) {
			LogEvaluationFailed(attribute.Expression, ex);
			throw new InvalidOperationException($"Failed to evaluate authorization expression '{attribute.Expression}'.", ex);
		}

		await next();
	}

	[LoggerMessage(LogLevel.Warning, "Authorization expression `{expression}` evaluation failed.")]
	internal partial void LogEvaluationFailed(string expression, Exception exception);

	private static CompiledExpression Compile(
		string expression,
		MethodInfo methodInfo,
		List<string> argKeys,
		object currentUser
	) {
		var interpreter = new Interpreter();
		var bindings = new List<Binding>();
		var dynParams = new List<Parameter>();

		var methodParams = methodInfo.GetParameters();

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

	private static object? Invoke(CompiledExpression compiled, ActionExecutingContext context, object currentUser) {
		var args = new object?[compiled.Bindings.Count];
		for (int i = 0; i < compiled.Bindings.Count; i++) {
			var binding = compiled.Bindings[i];
			args[i] = binding.Kind switch {
				BindingKind.ActionArgument => context.ActionArguments[binding.Name],
				BindingKind.User => currentUser,
				BindingKind.Service => context.HttpContext.RequestServices.GetService(binding.Type) ?? throw new InvalidOperationException($"Could not resolve service '{binding.Name}'"),
				_ => throw new InvalidOperationException("Unknown binding kind."),
			};
		}

		return compiled.Lambda.Invoke(args);
	}

	[GeneratedRegex(@"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ServiceTokenRegex();

	[LoggerMessage(Level = LogLevel.Information, Message = $"Start filter {nameof(AuthorizationExpressionFilter)} for url {{url}}")]
	private partial void LogStartExecuting(string url);
}