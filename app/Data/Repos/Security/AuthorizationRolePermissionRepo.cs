using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos.Security;

public class AuthorizationRolePermissionRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationRolePermissionEntity>(session, clock)
{
	internal async Task<AuthorizationRolePermissionEntity> GetByRoleAndPermission(AuthorizationRoleEntity role, AuthorizationPermissionEntity permission, CancellationToken cancellationToken) {
		return await session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync(cancellationToken);
	}

	internal async Task<List<KeyValuePair<string, string>>> PermissionsRolesAsync(CancellationToken cancellationToken = default) {
		return await session.Query<AuthorizationRolePermissionEntity>().Select(x => new KeyValuePair<string, string>(x.Permission.Name, x.Role.Name)).ToListAsync(cancellationToken);
	}
}