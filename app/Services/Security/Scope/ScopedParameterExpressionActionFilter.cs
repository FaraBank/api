namespace No1.FaraBank.Api.Services.Security.Scope;

using DynamicExpresso;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using No1.Commons.Utility;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Security;
using No1.FaraBank.Api.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

public partial class ScopedParameterExpressionActionFilter(ILogger<ScopedParameterExpressionActionFilter> logger) : IAsyncActionFilter
{
	// Cache key: method + parameter name + attribute index + "value"/"condition" + raw expression text.
	private static readonly ConcurrentDictionary<string, CompiledExpression> Cache = new();

	public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) {
		var controllerActionDescriptor = context.ActionDescriptor as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;

		var methodInfo = controllerActionDescriptor?.MethodInfo;
		if (methodInfo == null) {
			await next();
			return;
		}

		var actionName = $"{methodInfo.DeclaringType?.FullName}.{methodInfo.Name}";

		var parameters = methodInfo.GetParameters();
		var argKeys = context.ActionArguments.Keys.ToList();

		foreach (var parameter in parameters) {
			ArgumentException.ThrowIfNullOrWhiteSpace(parameter.Name);

			var scopeAttrs = parameter.GetCustomAttributes<ScopedParameterExpressionAttribute>().ToList();
			if (scopeAttrs.Count == 0) {
				continue;
			}

			this.LogAttributesFound(parameter.Name, actionName, scopeAttrs.Count);

			for (int attrIndex = 0; attrIndex < scopeAttrs.Count; attrIndex++) {
				var scopeAttr = scopeAttrs[attrIndex];

				// Evaluate condition first (if specified). Skip the value change if it's false.
				if (!string.IsNullOrWhiteSpace(scopeAttr.ConditionExpression)) {
					var conditionCacheKey = $"{actionName}|{parameter.Name}|{attrIndex}|condition|{scopeAttr.ConditionExpression}";

					bool conditionBool;
					try {
						var compiledCondition = Cache.GetOrAdd(conditionCacheKey, _ => {
							this.LogCompilingExpression(scopeAttr.ConditionExpression, parameter.Name, actionName);
							return Compile(scopeAttr.ConditionExpression, methodInfo, parameter, argKeys, GetCurrentUser(context));
						});

						var conditionResult = Invoke(compiledCondition, context, GetCurrentUser(context), parameter.Name);

						if (conditionResult is not bool b) {
							this.LogConditionNotBoolean(scopeAttr.ConditionExpression, parameter.Name, actionName, conditionResult);
							throw new InvalidOperationException($"ConditionExpression for parameter '{parameter.Name}' did not evaluate to a boolean. Expression: '{scopeAttr.ConditionExpression}'.");
						}

						conditionBool = b;
					} catch (Exception ex) when (ex is not InvalidOperationException) {
						this.LogConditionEvaluationError(ex, scopeAttr.ConditionExpression, parameter.Name, actionName);
						throw;
					}

					this.LogConditionResult(scopeAttr.ConditionExpression, parameter.Name, actionName, conditionBool);

					if (!conditionBool) {
						this.LogSkippingValueExpression(scopeAttr.ProviderExpression, parameter.Name, actionName);
						continue;
					}
				}

				var valueCacheKey = $"{actionName}|{parameter.Name}|{attrIndex}|value|{scopeAttr.ProviderExpression}";

				object? result;
				try {
					var compiledValue = Cache.GetOrAdd(valueCacheKey, _ => {
						this.LogCompilingExpression(scopeAttr.ProviderExpression, parameter.Name, actionName);
						return Compile(scopeAttr.ProviderExpression, methodInfo, parameter, argKeys, GetCurrentUser(context));
					});

					result = Invoke(compiledValue, context, GetCurrentUser(context), parameter.Name);
				} catch (Exception ex) {
					this.LogValueEvaluationError(ex, scopeAttr.ProviderExpression, parameter.Name, actionName);
					throw;
				}

				try {
					if (string.IsNullOrWhiteSpace(scopeAttr.PropertyPath)) {
						context.ActionArguments[parameter.Name] = ConvertResult(result, parameter.ParameterType);
						this.LogParameterReplaced(parameter.Name, actionName, scopeAttr.ProviderExpression);
					} else {
						var currentValue = context.ActionArguments[parameter.Name] ?? throw new InvalidOperationException($"Cannot apply scoped property '{scopeAttr.PropertyPath}' on parameter '{parameter.Name}' because its value is null.");

						SetNestedMember(currentValue, scopeAttr.PropertyPath, result, parameter.Name);
						context.ActionArguments[parameter.Name] = currentValue;

						this.LogPropertySet(scopeAttr.PropertyPath, parameter.Name, actionName, scopeAttr.ProviderExpression);
					}
				} catch (Exception ex) {
					this.LogApplyResultError(ex, scopeAttr.ProviderExpression, parameter.Name, scopeAttr.PropertyPath, actionName);
					throw;
				}
			}
		}

		await next();
	}

	private static LoggedInUser GetCurrentUser(ActionExecutingContext context) {
		var loggedInUserContract = context.HttpContext.RequestServices.GetRequiredService<ILoggedInUserContract>();
		return loggedInUserContract.GetLoggedInUser() ?? throw new ForbiddenException();
	}

	private static object? Invoke(CompiledExpression compiled, ActionExecutingContext context, object currentUser, string parameterName) {
		var args = new object?[compiled.Bindings.Count];
		for (int i = 0; i < compiled.Bindings.Count; i++) {
			var binding = compiled.Bindings[i];
			args[i] = binding.Kind switch {
				BindingKind.ActionArgument => context.ActionArguments[binding.Name],
				BindingKind.User => currentUser,
				BindingKind.Service => context.HttpContext.RequestServices.GetService(binding.Type) ?? throw new InvalidOperationException($"Could not resolve service '{binding.Name}' from DI for ScopeExpression on parameter '{parameterName}'."),
				_ => throw new InvalidOperationException("Unknown binding kind."),
			};
		}

		return compiled.Lambda.Invoke(args);
	}

	private static CompiledExpression Compile(
		string expression,
		MethodInfo methodInfo,
		ParameterInfo parameter,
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

			var serviceType = TypeUtility.ResolveType(typeName) ?? throw new InvalidOperationException($"Could not resolve type '{typeName}' for ScopeExpression on parameter '{parameter.Name}'.");

			dynParams.Add(new Parameter(typeName, serviceType));
			bindings.Add(new Binding(BindingKind.Service, typeName, serviceType));
		}

		// DynamicExpresso doesn't support '@' prefix identifiers; strip it before parsing.
		var cleanedExpression = ServiceTokenRegex().Replace(expression, m => m.Groups[1].Value);

		var lambda = interpreter.Parse(cleanedExpression, [.. dynParams]);

		return new CompiledExpression(lambda, bindings);
	}

	private static void SetNestedMember(object root, string path, object? value, string parameterName) {
		var segments = path.Split('.', StringSplitOptions.RemoveEmptyEntries);
		object current = root;

		for (int i = 0; i < segments.Length - 1; i++) {
			var member = ResolveMember(current.GetType(), segments[i]) ?? throw new InvalidOperationException($"Property/field '{segments[i]}' not found on type '{current.GetType().Name}' while resolving path '{path}' for parameter '{parameterName}'.");

			var next = GetMemberValue(member, current) ?? throw new InvalidOperationException($"Intermediate member '{segments[i]}' in path '{path}' is null for parameter '{parameterName}'.");

			current = next;
		}

		var lastSegment = segments[^1];
		var lastMember = ResolveMember(current.GetType(), lastSegment) ?? throw new InvalidOperationException($"Property/field '{lastSegment}' not found on type '{current.GetType().Name}' for parameter '{parameterName}'.");

		var targetType = GetMemberType(lastMember);
		var convertedValue = ConvertResult(value!, targetType);

		SetMemberValue(lastMember, current, convertedValue);
	}

	private static MemberInfo? ResolveMember(Type type, string name) {
		return (MemberInfo?)type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
			?? type.GetField(name, BindingFlags.Public | BindingFlags.Instance);
	}

	private static Type GetMemberType(MemberInfo member) => member switch {
		PropertyInfo p => p.PropertyType,
		FieldInfo f => f.FieldType,
		_ => throw new InvalidOperationException($"Unsupported member type '{member.MemberType}'."),
	};

	private static object? GetMemberValue(MemberInfo member, object instance) => member switch {
		PropertyInfo p => p.GetValue(instance),
		FieldInfo f => f.GetValue(instance),
		_ => throw new InvalidOperationException($"Unsupported member type '{member.MemberType}'."),
	};

	private static void SetMemberValue(MemberInfo member, object instance, object? value) {
		switch (member) {
			case PropertyInfo p:
				if (!p.CanWrite) {
					throw new InvalidOperationException($"Property '{p.Name}' on type '{instance.GetType().Name}' has no setter.");
				}

				p.SetValue(instance, value);
				break;
			case FieldInfo f:
				f.SetValue(instance, value);
				break;
			default:
				throw new InvalidOperationException($"Unsupported member type '{member.MemberType}'.");
		}
	}

	private static object? ConvertResult(object? result, Type targetType) {
		if (result == null) {
			return null;
		}

		if (targetType.IsInstanceOfType(result)) {
			return result;
		}

		try {
			return Convert.ChangeType(result, Nullable.GetUnderlyingType(targetType) ?? targetType);
		} catch {
			return result;
		}
	}

	[GeneratedRegex(@"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Compiled)]
	private static partial Regex ServiceTokenRegex();

	[LoggerMessage(Level = LogLevel.Warning, Message = "No logged in user found while executing action `{action}`.")]
	private partial void LogNoLoggedInUser(string action);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Found {count} ScopedParameterExpression attribute(s) on parameter `{parameter}` of action `{action}`.")]
	private partial void LogAttributesFound(string parameter, string action, int count);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Compiling expression `{expression}` for parameter `{parameter}` of action `{action}`.")]
	private partial void LogCompilingExpression(string expression, string parameter, string action);

	[LoggerMessage(Level = LogLevel.Error, Message = "ConditionExpression `{expression}` for parameter `{parameter}` of action `{action}` did not evaluate to a boolean (got `{result}`).")]
	private partial void LogConditionNotBoolean(string expression, string parameter, string action, object? result);

	[LoggerMessage(Level = LogLevel.Error, Message = "Error evaluating ConditionExpression `{expression}` for parameter `{parameter}` of action `{action}`.")]
	private partial void LogConditionEvaluationError(Exception exception, string expression, string parameter, string action);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Condition `{expression}` for parameter `{parameter}` of action `{action}` evaluated to {conditionResult}.")]
	private partial void LogConditionResult(string expression, string parameter, string action, bool conditionResult);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Skipping value expression `{expression}` for parameter `{parameter}` of action `{action}` because condition was false.")]
	private partial void LogSkippingValueExpression(string expression, string parameter, string action);

	[LoggerMessage(Level = LogLevel.Error, Message = "Error evaluating value expression `{expression}` for parameter `{parameter}` of action `{action}`.")]
	private partial void LogValueEvaluationError(Exception exception, string expression, string parameter, string action);

	[LoggerMessage(Level = LogLevel.Information, Message = "Replaced parameter `{parameter}` of action `{action}` using expression `{expression}`.")]
	private partial void LogParameterReplaced(string parameter, string action, string expression);

	[LoggerMessage(Level = LogLevel.Information, Message = "Set property `{propertyPath}` on parameter `{parameter}` of action `{action}` using expression `{expression}`.")]
	private partial void LogPropertySet(string propertyPath, string parameter, string action, string expression);

	[LoggerMessage(Level = LogLevel.Error, Message = "Error applying result of expression `{expression}` to parameter `{parameter}` (PropertyPath `{propertyPath}`) of action `{action}`.")]
	private partial void LogApplyResultError(Exception exception, string expression, string parameter, string? propertyPath, string action);
}