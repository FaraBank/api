using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Security.Requirements;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Services.Security.Authz;

public sealed class AuthorizationExpressionPolicyProvider(
	IOptions<AuthorizationOptions> options
) : DefaultAuthorizationPolicyProvider(options)
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
		return this.cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => CreatePolicyAsync(name))).Value;
	}

	private static Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		if (policyName.StartsWith(AuthorizationExpressionAttribute.PolicyPrefix, StringComparison.Ordinal)) {
			var expression = policyName[AuthorizationExpressionAttribute.PolicyPrefix.Length..];
			var policy = new AuthorizationPolicyBuilder()
				.RequireAuthenticatedUser()
				.AddRequirements(new AuthorizationExpressionRequirement(expression))
				.Build();
			return Task.FromResult<AuthorizationPolicy?>(policy);
		}

		var permissionPolicy = new AuthorizationPolicyBuilder()
			.AddRequirements(new PermissionRequirement(policyName))
			.Build();
		return Task.FromResult<AuthorizationPolicy?>(permissionPolicy);
	}
}