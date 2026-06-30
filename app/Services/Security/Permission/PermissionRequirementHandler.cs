using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Security.Requirements;

namespace No1.FaraBank.Api.Services.Security.RequirementHandlers;

public partial class PermissionRequirementHandler(
	IAuthorizationRolePermissionContract rolePermissionService,
	ILogger<PermissionRequirementHandler> logger
) : AuthorizationHandler<AuthorizationPermissionRequirement>, IAutoRegisterContractService
{
	private readonly Lazy<Task<Dictionary<string, string[]>>> lazyPermissionsRoles = new(() => rolePermissionService.PermissionsRolesAsync());

	[LoggerMessage(LogLevel.Warning, "There is no mapped role for permission `{permission}`")]
	internal partial void LogPermissionNotFound(string permission);

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		AuthorizationPermissionRequirement requirement
	) {
		if (context.User?.Identity?.IsAuthenticated != true) {
			context.Fail();
			return;
		}

		var permissionsRoles = await this.lazyPermissionsRoles.Value;
		if (!permissionsRoles.TryGetValue(requirement.Permission, out string[]? permissionRoles)) {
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