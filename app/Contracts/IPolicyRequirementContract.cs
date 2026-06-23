using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Contracts;

public interface IPolicyRequirementContract : IAutoRegisterContractService
{
	Task<IEnumerable<SecurityRequirementEntity>> PolicyRequirementsAsync(string policyName, CancellationToken cancellationToken = default);
}