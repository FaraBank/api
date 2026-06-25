using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Config;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config, CancellationToken cancellationToken = default) {
		if (config.IsEmpty()) {
			return;
		}

		await using var scope = app.Services.CreateAsyncScope();
		using var session = NullExpressionException.Exec(() => scope.ServiceProvider.GetService<NHibernate.ISession>());

		var requirementService = scope.ServiceProvider.GetRequiredService<IAuthorizationRequirementContract>();
		var permissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationPermissionContract>();
		var roleService = scope.ServiceProvider.GetRequiredService<IAuthorizationRoleContract>();
		var rolePermissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationRolePermissionContract>();
		var rolePermissionRequirementService = scope.ServiceProvider.GetRequiredService<IAuthorizationRolePermissionRequirementContract>();

		if (await requirementService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await permissionService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await roleService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await rolePermissionService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await rolePermissionRequirementService.AnyAsync(cancellationToken)) {
			return;
		}

		var requirements = new ConcurrentDictionary<string, AuthorizationRequirementEntity>();
		var permissions = new ConcurrentDictionary<string, AuthorizationPermissionEntity>();
		var roles = new ConcurrentDictionary<string, AuthorizationRoleEntity>();
		var rolePermissions = new ConcurrentDictionary<(string, string), AuthorizationRolePermissionEntity>();
		var rolePermissionRequirements = new ConcurrentDictionary<(string, string, string), AuthorizationRolePermissionRequirementEntity>();

		foreach (var requirement in config.Requirements) {
			requirements.GetOrAdd(requirement.Name, _ => requirementService.EnsureCreatedAsync(requirement, cancellationToken).Result);
		}

		foreach (var permissionEntry in config.PermissionsRoleRequirements) {
			var permissionEntity = permissions.GetOrAdd(permissionEntry.Key, _ => permissionService.EnsureCreatedAsync(permissionEntry.Key, cancellationToken).Result);
			foreach (var roleEntry in permissionEntry.Value) {
				var roleEntity = roles.GetOrAdd(roleEntry.Key, _ => roleService.EnsureCreatedAsync(roleEntry.Key, cancellationToken).Result);
				var rolePermission = rolePermissions.GetOrAdd((roleEntry.Key, permissionEntry.Key), _ => rolePermissionService.EnsureCreatedAsync(roleEntity, permissionEntity, cancellationToken).Result);
				foreach (var requirementKey in roleEntry.Value) {
					if (requirementKey.IsUseless()) {
						continue;
					}

					var requirementEntity = requirements[requirementKey];
					rolePermissionRequirements.GetOrAdd((rolePermission.Role.Name, rolePermission.Permission.Name, requirementEntity.Name), _ => rolePermissionRequirementService.EnsureCreatedAsync(rolePermission, requirementEntity, cancellationToken).Result);
				}
			}
		}

		await session.FlushAsync(cancellationToken);
	}
}