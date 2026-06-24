using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface ISecurityRolePermissionRequirementContract : IAutoRegisterContractService
{
	Task<SecurityRolePermissionRequirementEntity> EnsureCreatedAsync(SecurityRolePermissionEntity rolePermission, SecurityRequirementEntity requirementEntity, CancellationToken cancellationToken);
}