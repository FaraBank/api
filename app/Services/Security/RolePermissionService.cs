using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Services.Security;

public class RolePermissionService : ISecurityRolePermissionContract
{
	Task<SecurityRolePermissionEntity> ISecurityRolePermissionContract.EnsureCreatedAsync(SecurityRoleEntity role, SecurityPermissionEntity permission, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	Task<Dictionary<string, string[]>> ISecurityRolePermissionContract.PermissionsRolesAsync() {
		throw new NotImplementedException();
	}
}