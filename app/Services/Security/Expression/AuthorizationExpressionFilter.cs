using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

namespace No1.FaraBank.Api.Services.Security.Expression;

public sealed partial class AuthorizationExpressionFilter(IAuthorizationExpressionEvaluatorContract authorizationExpressionEvaluator, ILogger<AuthorizationExpressionFilter> logger) : IAsyncActionFilter
{
	public async Task OnActionExecutionAsync(
		ActionExecutingContext context,
		ActionExecutionDelegate next
	) {
		LogStartExecuting(context.HttpContext.Request.Path);

		ControllerActionDescriptor? controllerActionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
		MethodInfo? methodInfo = controllerActionDescriptor?.MethodInfo;
		if (methodInfo == null) {
			await next();
			return;
		}

		AuthorizationExpressionAttribute? attribute = methodInfo.GetCustomAttribute<AuthorizationExpressionAttribute>() ?? context.Controller.GetType().GetCustomAttribute<AuthorizationExpressionAttribute>();
		if (attribute == null) {
			await next();
			return;
		}

		if (context.HttpContext.User.Identity?.IsAuthenticated != true) {
			context.Result = new ForbidResult();
			return;
		}

		ParameterInfo[] methodParams = methodInfo.GetParameters();
		bool allowed = authorizationExpressionEvaluator.Evaluate(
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