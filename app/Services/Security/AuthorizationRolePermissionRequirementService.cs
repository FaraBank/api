using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Services.Security;

public class AuthorizationRolePermissionRequirementService(AuthorizationRolePermissionRequirementRepo repo) : IAuthorizationRolePermissionRequirementContract
{
	async Task<bool> IModelServiceContract.AnyAsync(CancellationToken cancellationToken) => await repo.AnyAsync(cancellationToken);

	async Task<AuthorizationRolePermissionRequirementEntity> IAuthorizationRolePermissionRequirementContract.EnsureCreatedAsync(AuthorizationRolePermissionEntity rolePermission, AuthorizationRequirementEntity requirement, CancellationToken cancellationToken) {
		var current = await repo.GetByRolePermissionAndRequirement(rolePermission, requirement, cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRolePermissionRequirementEntity { RolePermission = rolePermission, Requirement = requirement };
		await repo.PersistAsync(current, cancellationToken);

		return current;
	}

	Task<Dictionary<string, Dictionary<string, List<SecurityRequirementEntry>>>> IAuthorizationRolePermissionRequirementContract.PermissionsRolesRequirementsAsync(CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}
}