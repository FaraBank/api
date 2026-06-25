using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos.Security;

public class AuthorizationRolePermissionRequirementRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationRolePermissionRequirementEntity>(session, clock)
{
	internal async Task<AuthorizationRolePermissionRequirementEntity> GetByRolePermissionAndRequirement(AuthorizationRolePermissionEntity rolePermission, AuthorizationRequirementEntity requirement, CancellationToken cancellationToken) {
		return await session.Query<AuthorizationRolePermissionRequirementEntity>().Where(x => x.RolePermission == rolePermission && x.Requirement == requirement).FirstOrDefaultAsync(cancellationToken);
	}

	internal async Task<IEnumerable<KeyValuePair<string, KeyValuePair<string, AuthorizationRequirementEntity>>>> PermissionsRolesRequirementsAsync(CancellationToken cancellationToken) {
		return await session
			.Query<AuthorizationRolePermissionRequirementEntity>()
			.Select(x => new KeyValuePair<string, KeyValuePair<string, AuthorizationRequirementEntity>>(x.RolePermission.Permission.Name, new KeyValuePair<string, AuthorizationRequirementEntity>(x.RolePermission.Role.Name, x.Requirement)))
			.ToListAsync(cancellationToken);
	}
}