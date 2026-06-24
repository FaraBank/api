using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Services.Security;

namespace No1.FaraBank.Api.Security;

public partial class PermissionRequirementHandler(
	IAuthorizationRolePermissionContract rolePermissionService,
	IAuthorizationRolePermissionRequirementContract rolePermissionRequirementProvider,
	IEnumerable<IAuthorizationRequirementHandler> requirementHandlers,
	ILogger<PermissionRequirementHandler> logger
) : AuthorizationHandler<PermissionRequirement>, IAutoRegisterContractService
{
	private readonly Lazy<Task<Dictionary<string, string[]>>> lazyPermissionsRoles = new(() => rolePermissionService.PermissionsRolesAsync());

	private readonly Lazy<Task<Dictionary<string, Dictionary<string, List<SecurityRequirementEntry>>>>> lazyPermissionsRolesRequirements = new(() => rolePermissionRequirementProvider.PermissionsRolesRequirementsAsync());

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
				var result = await this.CheckDynamicRequirementsAsync(context, userRoles, requirement.Permission);
				if (result) {
					context.Succeed(requirement);
				}
			} else {
				context.Fail();
			}
		}
	}

	private async Task<bool> CheckDynamicRequirementsAsync(AuthorizationHandlerContext context, string[] roles, string permission) {
		foreach (var role in roles) {
			var rolePermissionRequirments = (await this.lazyPermissionsRolesRequirements.Value)[role][permission];
			if (rolePermissionRequirments.IsUsable()) {
				foreach (var requirement in rolePermissionRequirments) {
					var evaluator = requirementHandlers.First(x => x.SupportedRequirementType.Name == requirement.Class);

					if (!await evaluator.EvaluateAsync(
							context.User,
							context.Resource,
							requirement.Instance
					)) {
						return false;
					}
				}
			}
		}

		return true;
	}

	[LoggerMessage(LogLevel.Warning, "There is no mapped role for permission `{permission}`")]
	private partial void LogPermissionNotFound(string permission);
}