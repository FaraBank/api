using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Services.Security.Permission;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class AuthorizationPermissionAttribute : AuthorizeAttribute
{
	public const string PolicyPrefix = nameof(AuthorizationPermissionAttribute) + ";";

	public AuthorizationPermissionAttribute(Permissions permission) {
		Policy = PolicyPrefix + permission;
	}
}