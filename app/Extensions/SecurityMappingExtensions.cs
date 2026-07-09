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

		var rolePermissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationRolePermissionContract>();

		if (await rolePermissionService.AnyAsync(cancellationToken)) {
			return;
		}

		var rolePermissions = new ConcurrentDictionary<(string, string), AuthorizationRolePermissionEntity>();

		foreach (var permissionEntry in config.PermissionsRoles) {
			foreach (var roleEntry in permissionEntry.Value) {
				_ = rolePermissions.GetOrAdd((roleEntry, permissionEntry.Key), _ => rolePermissionService.EnsureCreatedAsync(roleEntry, permissionEntry.Key, cancellationToken).Result);
			}
		}

		await session.FlushAsync(cancellationToken);
	}
}