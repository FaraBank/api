using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface ISecurityRequirementContract : IAutoRegisterContractService
{
	Task<SecurityRequirementEntity> EnsureCreatedAsync(SecurityRequirementEntry requirement, CancellationToken cancellationToken);
}