using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Services.Security;

namespace No1.FaraBank.Api.Security;

public partial class PermissionRequirementHandler(
	ISecurityRolePermissionContract rolePermissionService,
	ILogger<PermissionRequirementHandler> logger
) : AuthorizationHandler<PermissionRequirement>, IAutoRegisterContractService
{
	private readonly Lazy<Task<Dictionary<string, string[]>>> lazyPermissionsRoles = new(() => rolePermissionService.PermissionsRolesAsync());

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		PermissionRequirement requirement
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

	[LoggerMessage(LogLevel.Warning, "There is no mapped role for permission `{permission}`")]
	private partial void LogPermissionNotFound(string permission);
}