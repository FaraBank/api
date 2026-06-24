using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface ISecurityRoleContract : IAutoRegisterContractService
{
	Task<SecurityRoleEntity> EnsureCreatedAsync(string key, CancellationToken cancellationToken = default);
}