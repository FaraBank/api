using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Services.Security.Authorization;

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

	async Task<Dictionary<string, Dictionary<string, IEnumerable<AuthorizationRequirementEntity>>>> IAuthorizationRolePermissionRequirementContract.PermissionsRolesRequirementsAsync(CancellationToken cancellationToken) {
		var result = (await repo.PermissionsRolesRequirementsAsync(cancellationToken))
			.GroupBy(x => x.Key)
			.ToDictionary(
				x => x.Key,
				x => x.GroupBy(xx => xx.Value.Key).ToDictionary(xx => xx.Key, xx => xx.Select(xxx => xxx.Value.Value))
			);
		var a = await repo.PermissionsRolesRequirementsAsync(cancellationToken);
		var b = a.GroupBy(x => x.Key);
		var c = b.ToDictionary(x => x.Key, x => GroupNested(x));
		Console.Write("c:" + c.GetType());
		return result;
	}

	private static object GroupNested(IGrouping<string, KeyValuePair<string, KeyValuePair<string, AuthorizationRequirementEntity>>> x) {
		var a = x.GroupBy(xx => xx.Value.Key);
		var b = a.ToDictionary(xx => xx.Key, xx => xx.Select(xxx => xxx.Value.Value));
		return b;
	}
}