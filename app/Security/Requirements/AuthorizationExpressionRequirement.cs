using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Security.Requirements;

public sealed class AuthorizationExpressionRequirement(string expression) : IAuthorizationRequirement
{
	public string Expression { get; } = expression;
}