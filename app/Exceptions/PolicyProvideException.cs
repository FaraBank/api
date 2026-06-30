using No1.FaraBank.Api.Contracts.Security;

namespace No1.FaraBank.Api.Exceptions;

public class PolicyProvideException(string policyName, IEnumerable<IDynamicAuthorizationPolicyProvider> providers) : Exception($"Unable to find or generate policy `{policyName}` using providers: {providers.Select(x => x.GetType().Name)}")
{
}