using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts;

public interface IDynamicAuthorizationPolicyProvider : IContract
{
	Task<AuthorizationPolicy?> GetPolicyAsync(string policyName, CancellationToken cancellationToken = default);
}