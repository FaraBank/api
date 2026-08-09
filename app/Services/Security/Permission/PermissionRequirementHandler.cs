using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Security.Requirements;

namespace No1.FaraBank.Api.Services.Security.Permission;

public partial class PermissionRequirementHandler(IAuthorizationCache authorizationCache, ILogger<PermissionRequirementHandler> logger) : AuthorizationHandler<AuthorizationPermissionRequirement>, ISingleton
{
	[LoggerMessage(LogLevel.Warning, "There is no mapped role for permission `{permission}`")]
	internal partial void LogPermissionNotFound(Permissions permission);

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		AuthorizationPermissionRequirement requirement
	) {
		if (context.User?.Identity?.IsAuthenticated != true) {
			context.Fail();
			return;
		}

		if ((await authorizationCache.GetRolesAsync(requirement.Permission)) is not string[] permissionRoles) {
			this.LogPermissionNotFound(requirement.Permission);
			context.Fail();
		} else {
			var userRoles = LoggedInUserService.ExtractUser(context.User).Roles;
			bool matched = permissionRoles.ContainsAny(userRoles);
			if (matched) {
				context.Succeed(requirement);
			} else {
				context.Fail();
			}
		}
	}
}