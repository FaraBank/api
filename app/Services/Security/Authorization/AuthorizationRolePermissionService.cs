using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Services.Security.Authorization;

public class AuthorizationRolePermissionService(AuthorizationRolePermissionRepo repo) : IAuthorizationRolePermissionContract
{
	async Task<bool> IModelServiceContract.AnyAsync(CancellationToken cancellationToken) => await repo.AnyAsync(cancellationToken);

	async Task<AuthorizationRolePermissionEntity> IAuthorizationRolePermissionContract.EnsureCreatedAsync(AuthorizationRoleEntity role, AuthorizationPermissionEntity permission, CancellationToken cancellationToken) {
		var current = await repo.GetByRoleAndPermission(role, permission, cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRolePermissionEntity { Role = role, Permission = permission };
		await repo.PersistAsync(current, cancellationToken);

		return current;
	}

	async Task<Dictionary<string, string[]>> IAuthorizationRolePermissionContract.PermissionsRolesAsync(CancellationToken cancellationToken) {
		return (await repo.PermissionsRolesAsync(cancellationToken)).GroupBy(x => x.Key).ToDictionary(x => x.Key, x => x.Select(y => y.Value).ToArray());
	}
}