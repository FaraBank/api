using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IDynamicAuthorizationPolicyProvider : IAutoRegisterContractService
{
	Task<AuthorizationPolicy?> GetPolicyAsync(string policyName, CancellationToken cancellationToken);
}