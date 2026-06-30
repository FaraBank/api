using No1.Commons.Exceptions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Extensions;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config, CancellationToken cancellationToken = default) {
		if (config.IsEmpty()) {
			return;
		}

		await using var scope = app.Services.CreateAsyncScope();
		using var session = NullExpressionException.Exec(() => scope.ServiceProvider.GetService<NHibernate.ISession>());

		var permissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationPermissionContract>();
		var roleService = scope.ServiceProvider.GetRequiredService<IAuthorizationRoleContract>();
		var rolePermissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationRolePermissionContract>();

		if (await permissionService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await roleService.AnyAsync(cancellationToken)) {
			return;
		}

		if (await rolePermissionService.AnyAsync(cancellationToken)) {
			return;
		}

		var permissions = new ConcurrentDictionary<string, AuthorizationPermissionEntity>();
		var roles = new ConcurrentDictionary<string, AuthorizationRoleEntity>();
		var rolePermissions = new ConcurrentDictionary<(string, string), AuthorizationRolePermissionEntity>();

		foreach (var permissionEntry in config.PermissionsRoleRequirements) {
			var permissionEntity = permissions.GetOrAdd(permissionEntry.Key, _ => permissionService.EnsureCreatedAsync(permissionEntry.Key, cancellationToken).Result);
			foreach (var roleEntry in permissionEntry.Value) {
				var roleEntity = roles.GetOrAdd(roleEntry, key => roleService.EnsureCreatedAsync(key, cancellationToken).Result);
				_ = rolePermissions.GetOrAdd((roleEntry, permissionEntry.Key), _ => rolePermissionService.EnsureCreatedAsync(roleEntity, permissionEntity, cancellationToken).Result);
			}
		}

		await session.FlushAsync(cancellationToken);
	}
}