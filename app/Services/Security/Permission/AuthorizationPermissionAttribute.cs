using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Permission;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class AuthorizationPermissionAttribute : AuthorizeAttribute
{
	public const string PolicyPrefix = nameof(AuthorizationPermissionAttribute) + ";";

	public AuthorizationPermissionAttribute(string permission) {
		ArgumentException.ThrowIfNullOrWhiteSpace(permission);
		this.Policy = PolicyPrefix + permission;
	}
}