using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Security.Requirements;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Security;

public partial class DynamicPolicyProvider(
	IOptions<AuthorizationOptions> options,
	ILogger<DynamicPolicyProvider> logger
) : DefaultAuthorizationPolicyProvider(options), IAutoRegisterContractService
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
		return this.cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => CreatePolicyAsync(name))).Value;
	}

	private static Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		var policy = new AuthorizationPolicyBuilder()
				.AddRequirements(new PermissionRequirement(policyName))
				.Build();
		return Task.FromResult<AuthorizationPolicy?>(policy);
	}

	[LoggerMessage(Level = LogLevel.Debug, Message = "Policy {policyName} enriched with `{requirementNames}` requirements")]
	private partial void LogRequirements(string policyName, IEnumerable<string> requirementNames);
}