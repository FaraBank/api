using NHibernate.Linq;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Security.Persistence;

public class AuthorizationRolePermissionService(NHibernate.ISession session) : ModelServiceBase<AuthorizationRolePermissionEntity>(session), IAuthorizationRolePermissionContract
{
	async Task<AuthorizationRolePermissionEntity> IAuthorizationRolePermissionContract.EnsureCreatedAsync(string role, Permissions permission, CancellationToken cancellationToken) {
		var current = await session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync(cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRolePermissionEntity { Role = role, Permission = permission };
		await session.SaveOrUpdateAsync(current, cancellationToken);

		return current;
	}

	async Task<Dictionary<Permissions, string[]>> IAuthorizationRolePermissionContract.PermissionsRolesAsync(CancellationToken cancellationToken) {
		return (await session.Query<AuthorizationRolePermissionEntity>().Select(x => new KeyValuePair<Permissions, string>(x.Permission, x.Role)).ToListAsync(cancellationToken)).GroupBy(x => x.Key).ToDictionary(x => x.Key, x => x.Select(y => y.Value).ToArray());
	}
}