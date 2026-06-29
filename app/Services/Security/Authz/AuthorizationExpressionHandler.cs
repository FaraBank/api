using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Authz;

public sealed partial class AuthorizationExpressionHandler(
	IServiceProvider serviceProvider,
	IHttpContextAccessor httpContextAccessor,
	ILogger<AuthorizationExpressionHandler> logger
) : AuthorizationHandler<AuthorizationExpressionRequirement>
{
	protected override Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		AuthorizationExpressionRequirement requirement
	) {
		if (context.User?.Identity?.IsAuthenticated != true) {
			context.Fail();
			return Task.CompletedTask;
		}

		var httpContext = this.ResolveHttpContext(context);
		if (httpContext == null) {
			this.LogMissingHttpContext(requirement.Expression);
			context.Fail();
			return Task.CompletedTask;
		}

		try {
			var user = LoggedInUserService.ExtractUser(context.User);
			var allowed = AuthorizationExpressionEvaluator.Evaluate(
				requirement.Expression,
				user,
				httpContext,
				serviceProvider
			);
			if (allowed) {
				context.Succeed(requirement);
			} else {
				context.Fail();
			}
		} catch (Exception exception) {
			this.LogEvaluationFailed(requirement.Expression, exception);
			context.Fail();
		}

		return Task.CompletedTask;
	}

	private HttpContext? ResolveHttpContext(AuthorizationHandlerContext context) {
		if (context.Resource is HttpContext httpContext) {
			return httpContext;
		}

		if (context.Resource is Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext filterContext) {
			return filterContext.HttpContext;
		}

		return httpContextAccessor.HttpContext;
	}

	[LoggerMessage(LogLevel.Warning, "Authorization expression `{expression}` could not be evaluated because HttpContext is unavailable.")]
	private partial void LogMissingHttpContext(string expression);

	[LoggerMessage(LogLevel.Warning, "Authorization expression `{expression}` evaluation failed.")]
	private partial void LogEvaluationFailed(string expression, Exception exception);
}