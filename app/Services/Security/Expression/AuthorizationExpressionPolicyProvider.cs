using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Security.Requirements;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Services.Security.Expression;

public sealed class AuthorizationExpressionPolicyProvider() : IDynamicAuthorizationPolicyProvider
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	Task<AuthorizationPolicy?> IDynamicAuthorizationPolicyProvider.GetPolicyAsync(string policyName, CancellationToken cancellationToken) {
		return this.cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => CreatePolicyAsync(name))).Value;
	}

	private static Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		if (!policyName.StartsWith(AuthorizationExpressionAttribute.PolicyPrefix, StringComparison.Ordinal)) {
			return Task.FromResult<AuthorizationPolicy?>(null);
		}

		var expression = policyName[AuthorizationExpressionAttribute.PolicyPrefix.Length..];
		var policy = new AuthorizationPolicyBuilder()
			.RequireAuthenticatedUser()
			.AddRequirements(new AuthorizationExpressionRequirement(expression))
			.Build();
		return Task.FromResult<AuthorizationPolicy?>(policy);
	}
}