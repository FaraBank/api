using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Services.Security;

public class PolicyRequirementService(PolicyRequirementRepo repo) : IPolicyRequirementContract
{
	async Task<IEnumerable<SecurityRequirementEntity>> IPolicyRequirementContract.PolicyRequirementsAsync(string policyName, CancellationToken cancellationToken) {
		return (await repo.FilterByPolicyNameAsync(policyName, cancellationToken)).Select(x => x.Requirement);
	}
}