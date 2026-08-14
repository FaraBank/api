using DynamicExpresso;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using No1.Commons.Utility;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Security.Expression;

public sealed partial class AuthorizationExpressionFilter(IAuthorizationExpressionEvaluatorContract authorizationExpressionEvaluator, ILogger<AuthorizationExpressionFilter> logger) : IAsyncActionFilter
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

		var methodParams = methodInfo.GetParameters();
		var allowed = authorizationExpressionEvaluator.Evaluate(
			attribute.Expression,
			context.ActionArguments,
			methodParams
		);

		if (!allowed) {
			context.Result = new ForbidResult();
			return;
		}

		await next();
	}

	[LoggerMessage(Level = LogLevel.Information, Message = $"Start filter {nameof(AuthorizationExpressionFilter)} for url {{url}}")]
	private partial void LogStartExecuting(string url);
}