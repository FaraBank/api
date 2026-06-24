using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRolePermissionRequirementContract : IModelServiceContract
{
	Task<AuthorizationRolePermissionRequirementEntity> EnsureCreatedAsync(AuthorizationRolePermissionEntity rolePermission, AuthorizationRequirementEntity requirement, CancellationToken cancellationToken);

	Task<Dictionary<string, Dictionary<string, List<SecurityRequirementEntry>>>> PermissionsRolesRequirementsAsync(CancellationToken cancellationToken = default);
}