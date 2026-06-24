using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Config;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config, CancellationToken cancellationToken = default) {
		if (config.IsEmpty()) {
			return;
		}

		await using var scope = app.Services.CreateAsyncScope();
		using var session = NullExpressionException.Exec(() => app.Services.GetService<NHibernate.ISession>());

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

		var requirements = new Dictionary<string, AuthorizationRequirementEntity>();
		foreach (var requirement in config.Requirements) {
			requirements.Add(requirement.Name, await requirementService.EnsureCreatedAsync(requirement, cancellationToken));
		}

		foreach (var permissionEntry in config.PermissionsRoleRequirements) {
			var permissionEntity = await permissionService.EnsureCreatedAsync(permissionEntry.Key, cancellationToken);
			foreach (var roleEntry in permissionEntry.Value) {
				var roleEntity = await roleService.EnsureCreatedAsync(roleEntry.Key, cancellationToken);
				var rolePermission = await rolePermissionService.EnsureCreatedAsync(roleEntity, permissionEntity, cancellationToken);
				foreach (var requirementKey in roleEntry.Value) {
					if (requirementKey.IsUseless()) {
						continue;
					}

					var requirementEntity = requirements[requirementKey];
					await rolePermissionRequirementService.EnsureCreatedAsync(rolePermission, requirementEntity, cancellationToken);
				}
			}
		}
	}
}