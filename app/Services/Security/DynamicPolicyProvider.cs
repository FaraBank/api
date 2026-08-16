using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using System.Collections.Concurrent;

namespace No1.FaraBank.Api.Services.Security;

public partial class DynamicPolicyProvider(
	IOptions<AuthorizationOptions> options,
	ILogger<DynamicPolicyProvider> logger,
	IEnumerable<IDynamicAuthorizationPolicyProvider> dynamicAuthorizationPolicyProviders
) : DefaultAuthorizationPolicyProvider(options), IContract
{
	private readonly ConcurrentDictionary<string, Lazy<Task<AuthorizationPolicy?>>> cache = new();

	public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
		return cache.GetOrAdd(policyName, name => new Lazy<Task<AuthorizationPolicy?>>(() => CreatePolicyAsync(name))).Value;
	}

	private async Task<AuthorizationPolicy?> CreatePolicyAsync(string policyName) {
		foreach (IDynamicAuthorizationPolicyProvider item in dynamicAuthorizationPolicyProviders) {
			LogProcessing(policyName, item);
			AuthorizationPolicy? policy = await item.GetPolicyAsync(policyName);
			LogProcesed(policyName, item, policy);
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