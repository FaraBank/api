using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Config;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config, CancellationToken cancellationToken = default) {
		if (config.IsEmpty()) {
			return;
		}

		await using var scope = app.Services.CreateAsyncScope();
		var policyRequirementRepo = scope.ServiceProvider.GetRequiredService<SecurityPermissionRepo>();
		var securutyRequirementRepo = scope.ServiceProvider.GetRequiredService<SecurityRequirementRepo>();
		var roleRepo = scope.ServiceProvider.GetRequiredService<SecurityRoleRepo>();
		var rolePermissionRepo = scope.ServiceProvider.GetRequiredService<SecurityRolePermissionRepo>();
		var rolePermissionRequirementRepo = scope.ServiceProvider.GetRequiredService<SecurityRolePermissionRequirementRepo>();

		if (
			await policyRequirementRepo.AnyAsync(cancellationToken) ||
			await securutyRequirementRepo.AnyAsync(cancellationToken) ||
			await roleRepo.AnyAsync(cancellationToken) ||
			await rolePermissionRepo.AnyAsync(cancellationToken) ||
			await rolePermissionRequirementRepo.AnyAsync(cancellationToken)) {
			return;
		}

		var requirementService = scope.ServiceProvider.GetRequiredService<ISecurityRequirementContract>();
		var permissionService = scope.ServiceProvider.GetRequiredService<ISecurityPermissionContract>();
		var roleService = scope.ServiceProvider.GetRequiredService<ISecurityRoleContract>();
		var rolePermissionService = scope.ServiceProvider.GetRequiredService<ISecurityRolePermissionContract>();
		var rolePermissionRequirementService = scope.ServiceProvider.GetRequiredService<ISecurityRolePermissionRequirementContract>();

		var requirements = new Dictionary<string, SecurityRequirementEntity>();
		foreach (var requirement in config.SecurityRequirements) {
			requirements.Add(requirement.Name, await requirementService.EnsureCreatedAsync(requirement, cancellationToken));
		}

		foreach (var role in config.RolePermissionsRequirements) {
			var roleEntity = await roleService.EnsureCreatedAsync(role.Key, cancellationToken);
			foreach (var permissionEntry in role.Value) {
				var permissionEntity = await permissionService.EnsureCreatedAsync(permissionEntry.Key, cancellationToken);
				var rolePermission = await rolePermissionService.EnsureCreatedAsync(roleEntity, permissionEntity, cancellationToken);
				foreach (var requirementKey in permissionEntry.Value) {
					var requirementEntity = requirements[requirementKey];
					await rolePermissionRequirementService.EnsureCreatedAsync(rolePermission, requirementEntity, cancellationToken);
				}
			}
		}
	}
}