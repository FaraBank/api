using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Security.Requirements;
using No1.FaraBank.Api.Services.Security.Permission;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Security.Permission;

public partial class PermissionPolicyProvider(
	ILogger<PermissionPolicyProvider> logger
) : IDynamicAuthorizationPolicyProvider
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	Task<AuthorizationPolicy?> IDynamicAuthorizationPolicyProvider.GetPolicyAsync(string policyName, CancellationToken cancellationToken) {
		return cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => CreatePolicyAsync(name))).Value;
	}

	private static Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		if (!policyName.StartsWith(AuthorizationPermissionAttribute.PolicyPrefix)) {
			return Task.FromResult<AuthorizationPolicy?>(null);
		}

		Permissions permission = Enum.Parse<Permissions>(policyName[AuthorizationPermissionAttribute.PolicyPrefix.Length..]);

		AuthorizationPolicy policy = new AuthorizationPolicyBuilder()
			.AddRequirements(new AuthorizationPermissionRequirement(permission))
			.Build();
		return Task.FromResult<AuthorizationPolicy?>(policy);
	}

	[LoggerMessage(Level = LogLevel.Debug, Message = "Policy {policyName} enriched with `{requirementNames}` requirements")]
	private partial void LogRequirements(string policyName, IEnumerable<string> requirementNames);
}