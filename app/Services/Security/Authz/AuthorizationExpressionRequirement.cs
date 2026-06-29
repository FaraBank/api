using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Authz;

public sealed class AuthorizationExpressionRequirement(string expression) : IAuthorizationRequirement
{
	public string Expression { get; } = expression;
}