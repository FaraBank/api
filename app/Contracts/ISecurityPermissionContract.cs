using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface ISecurityPermissionContract : IAutoRegisterContractService
{
	Task<SecurityPermissionEntity> EnsureCreatedAsync(string key, CancellationToken cancellationToken);
}