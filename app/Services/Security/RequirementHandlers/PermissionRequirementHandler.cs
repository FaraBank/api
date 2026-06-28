using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Security.Requirements;
using System.Text.Json;

namespace No1.FaraBank.Api.Services.Security.RequirementHandlers;

public partial class PermissionRequirementHandler(
	IAuthorizationRolePermissionContract rolePermissionService,
	IAuthorizationRolePermissionRequirementContract rolePermissionRequirementProvider,
	IEnumerable<IAuthorizationRequirementHandler> requirementHandlers,
	ILogger<PermissionRequirementHandler> logger
) : AuthorizationHandler<PermissionRequirement>, IAutoRegisterContractService
{
	private readonly Lazy<Task<Dictionary<string, string[]>>> lazyPermissionsRoles = new(() => rolePermissionService.PermissionsRolesAsync());

	private readonly Lazy<Task<Dictionary<string, Dictionary<string, IEnumerable<AuthorizationRequirementEntity>>>>> lazyPermissionsRolesRequirements = new(() => rolePermissionRequirementProvider.PermissionsRolesRequirementsAsync());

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

	private static IAuthorizationRequirement GetRequirementObject(AuthorizationRequirementEntity requirement) {
		if (requirement.Data.IsUsable()) {
			return WrongTypeException<IAuthorizationRequirement>.As(() => JsonSerializer.Deserialize(requirement.Data, requirement.Class));
		} else {
			return WrongTypeException<IAuthorizationRequirement>.As(() => Activator.CreateInstance(requirement.Class));
		}
	}

	private async Task<bool> CheckDynamicRequirementsAsync(AuthorizationHandlerContext context, string[] roles, string permission) {
		var permissionsRolesRequirements = await this.lazyPermissionsRolesRequirements.Value;
		if (!permissionsRolesRequirements.TryGetValue(permission, out var roleRequirements)) {
			return true;
		}

		foreach (var role in roles) {
			if (!roleRequirements.TryGetValue(role, out var roleRequirement)) {
				continue;
			}

			if (roleRequirement.IsUsable()) {
				foreach (var requirement in roleRequirement) {
					var evaluator = requirementHandlers.First(x => x.SupportedRequirementType == requirement.Class);

					if (!await evaluator.EvaluateAsync(
							context.User,
							context.Resource,
							GetRequirementObject(requirement)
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