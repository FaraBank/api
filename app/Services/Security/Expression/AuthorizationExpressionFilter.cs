using DynamicExpresso;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using No1.Commons.Utility;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Security.Expression;

public sealed partial class AuthorizationExpressionFilter(IServiceProvider serviceProvider, ILogger<AuthorizationExpressionFilter> logger) : IAsyncActionFilter
{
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

		var methodParams = methodInfo.GetParameters();
		AuthorizationExpressionExecuter.Execute(
			logger,
			attribute.Expression,
			context.ActionArguments.Keys.ToList(),
			methodParams,
			user,
			context.ActionArguments,
			serviceProvider
			);

		string cacheKey = $"{methodInfo.DeclaringType?.FullName}.{methodInfo.Name}({string.Join(",", methodInfo.GetParameters().Select(x => x.ParameterType.Name + " " + x.Name))}";
		var argKeys = context.ActionArguments.Keys.ToList();
		var compiled = AuthorizationExpressionExecuter.Cache.GetOrAdd(cacheKey, TryThrow(() => Compile(attribute.Expression, methodInfo, argKeys, user), x => LogEvaluationFailed(attribute.Expression, x)));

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
}