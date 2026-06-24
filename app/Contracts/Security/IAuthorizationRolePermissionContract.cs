using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRolePermissionContract : IModelServiceContract
{
	Task<AuthorizationRolePermissionEntity> EnsureCreatedAsync(AuthorizationRoleEntity role, AuthorizationPermissionEntity permission, CancellationToken cancellationToken = default);

	Task<Dictionary<string, string[]>> PermissionsRolesAsync(CancellationToken cancellationToken = default);
}