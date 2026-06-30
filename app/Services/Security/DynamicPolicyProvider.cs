using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Exceptions;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Security;

public partial class DynamicPolicyProvider(
	IOptions<AuthorizationOptions> options,
	ILogger<DynamicPolicyProvider> logger,
	IEnumerable<IDynamicAuthorizationPolicyProvider> dynamicAuthorizationPolicyProviders
) : DefaultAuthorizationPolicyProvider(options), IAutoRegisterContractService
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
		return this.cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => this.CreatePolicyAsync(name))).Value;
	}

	private async Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		foreach (var item in dynamicAuthorizationPolicyProviders) {
			this.LogProcessing(policyName, item);
			var policy = await item.GetPolicyAsync(policyName, default);
			this.LogProcesed(policyName, item, policy);
			if (policy.HasValue()) {
				return policy;
			}
		}

		throw new PolicyProvideException(policyName, dynamicAuthorizationPolicyProviders);
	}

	[LoggerMessage(Level = LogLevel.Debug, Message = "Processing policy `{policyName}` with `{provider}`")]
	private partial void LogProcessing(string policyName, IDynamicAuthorizationPolicyProvider provider);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Policy `{policyName}` with `{provider}` processed finished with result: {result}")]
	private partial void LogProcesed(string policyName, IDynamicAuthorizationPolicyProvider provider, AuthorizationPolicy? result);
}