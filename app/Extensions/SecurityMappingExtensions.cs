using No1.Commons.Exceptions;
using No1.Commons.Utility;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;
using System.Collections.Concurrent;
using System.Configuration;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Extensions;

public static class SecurityMappingExtensions
{
	public static async Task PersistSecurityMappings(this WebApplication app, SecurityMappingConfig config, CancellationToken cancellationToken = default) {
		if (config.IsEmpty()) {
			return;
		}

		await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
		using ISession session = NullExpressionException.Exec(() => scope.ServiceProvider.GetService<ISession>());

		IAuthorizationRolePermissionContract rolePermissionService = scope.ServiceProvider.GetRequiredService<IAuthorizationRolePermissionContract>();

		if (await rolePermissionService.AnyAsync(cancellationToken)) {
			return;
		}

		ConcurrentDictionary<(string, string), AuthorizationRolePermissionEntity> rolePermissions = new();

		foreach (KeyValuePair<string, List<string>> permissionEntry in config.PermissionsRoles) {
			Permissions permission = ParseUtility.ParseAsEnum<Permissions>(permissionEntry.Key) ?? throw new ConfigurationErrorsException($"Unable convert {permissionEntry.Key} to {nameof(Permissions)}.");
			foreach (string roleEntry in permissionEntry.Value) {
				_ = rolePermissions.GetOrAdd((roleEntry, permissionEntry.Key), _ => rolePermissionService.EnsureCreatedAsync(roleEntry, permission, cancellationToken).Result);
			}
		}

		await session.FlushAsync(cancellationToken);
	}
}