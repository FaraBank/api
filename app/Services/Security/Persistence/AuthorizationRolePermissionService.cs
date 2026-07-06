using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Security.Persistence;

public class AuthorizationRolePermissionService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<AuthorizationRolePermissionEntity>(session, clock), IAuthorizationRolePermissionContract
{
	async Task<AuthorizationRolePermissionEntity> IAuthorizationRolePermissionContract.EnsureCreatedAsync(string role, string permission, CancellationToken cancellationToken) {
		var current = await session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Deleted == null && x.Role == role && x.Permission == permission).FirstOrDefaultAsync(cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRolePermissionEntity { Role = role, Permission = permission };
		await session.SaveOrUpdateAsync(current, cancellationToken);

		return current;
	}

	async Task<Dictionary<string, string[]>> IAuthorizationRolePermissionContract.PermissionsRolesAsync(CancellationToken cancellationToken) {
		Console.WriteLine($"PermissionsRolesAsync: session id: {session}");
		return (await session.Query<AuthorizationRolePermissionEntity>().Select(x => new KeyValuePair<string, string>(x.Permission, x.Role)).ToListAsync(cancellationToken)).GroupBy(x => x.Key).ToDictionary(x => x.Key, x => x.Select(y => y.Value).ToArray());
	}
}