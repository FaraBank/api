using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRolePermissionContract : IModelServiceContract<AuthorizationRolePermissionEntity>
{
	Task<AuthorizationRolePermissionEntity> EnsureCreatedAsync(string role, Permissions permission, CancellationToken cancellationToken = default);

	Task<Dictionary<Permissions, string[]>> PermissionsRolesAsync(CancellationToken cancellationToken = default);
}