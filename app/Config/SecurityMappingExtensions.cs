using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Config;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config) {
		if (config.IsEmpty()) {
			return;
		}

		await using var scope = app.Services.CreateAsyncScope();
		var policyRequirementRepo = scope.ServiceProvider.GetRequiredService<PolicyRequirementRepo>();
		var securutyRequirementRepo = scope.ServiceProvider.GetRequiredService<SecurityRequirementRepo>();
		var rolePermissionRepo = scope.ServiceProvider.GetRequiredService<RolePermissionRepo>();
		if (await policyRequirementRepo.AnyAsync() || await rolePermissionRepo.AnyAsync() || await securutyRequirementRepo.AnyAsync()) {
			return;
		}

		foreach (var requirement in config.Requirements) {
			await securutyRequirementRepo.PersistAsync(new SecurityRequirementEntity { Name = requirement.Name, Type = requirement.Type, Data = requirement.Data });
		}

		foreach (var rolePermission in config.RolePermissions) {
			foreach (var permission in rolePermission.Value) {
				await rolePermissionRepo.PersistAsync(new RolePermissionEntity() { Role = rolePermission.Key, Permission = permission! });
			}
		}
	}
}