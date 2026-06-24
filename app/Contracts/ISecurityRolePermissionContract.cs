using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface ISecurityRolePermissionContract : IAutoRegisterContractService
{
	Task<SecurityRolePermissionEntity> EnsureCreatedAsync(SecurityRoleEntity role, SecurityPermissionEntity permission, CancellationToken cancellationToken = default);

	Task<Dictionary<string, string[]>> PermissionsRolesAsync();
}