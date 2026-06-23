using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace No1.FaraBank.Api.Security;

public partial class DynamicPolicyProvider(
	IOptions<AuthorizationOptions> options,
	IPolicyRequirementContract policyRequirement,
	ILogger<DynamicPolicyProvider> logger
) : DefaultAuthorizationPolicyProvider(options), IAutoRegisterContractService
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	private IPolicyRequirementContract PolicyRequirementProvider { get; } = policyRequirement;

	public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
		return this.cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => this.CreatePolicyAsync(name))).Value;
	}

	private async Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		var requirements = (await this.PolicyRequirementProvider.PolicyRequirementsAsync(policyName))
			.Select<SecurityRequirementEntity, (SecurityRequirementEntity Entity, IAuthorizationRequirement? Requirement)>(x => new(x, JsonSerializer.Deserialize(x.Data, x.Type) as IAuthorizationRequirement));

		if (requirements.Any(x => x.Requirement == null)) {
			throw new ArgumentException($"These requirements' classes are not IAuthorizationRequirement: {string.Join(",", requirements.Where(x => x.Requirement == null).Select(x => x.Entity.Type.Name))}");
		}

		this.LogRequirements(policyName, requirements.Select(x => x.Entity.Name));

		return new AuthorizationPolicyBuilder()
			.AddRequirements(new PermissionRequirement(policyName))
			.AddRequirements([.. requirements.Select(x => x.Requirement!)])
			.Build();
	}

	[LoggerMessage(Level = LogLevel.Debug, Message = "Policy {policyName} enriched with `{requirementNames}` requirements")]
	private partial void LogRequirements(string policyName, IEnumerable<string> requirementNames);
}