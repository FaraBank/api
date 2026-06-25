using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRolePermissionRequirementContract : IModelServiceContract
{
	Task<AuthorizationRolePermissionRequirementEntity> EnsureCreatedAsync(AuthorizationRolePermissionEntity rolePermission, AuthorizationRequirementEntity requirement, CancellationToken cancellationToken);

	Task<Dictionary<string, Dictionary<string, IEnumerable<AuthorizationRequirementEntity>>>> PermissionsRolesRequirementsAsync(CancellationToken cancellationToken = default);
}