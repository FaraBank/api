using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Security.Requirements;

public sealed class AuthorizationPermissionRequirement(Permissions permission) : IAuthorizationRequirement
{
	public Permissions Permission { get; } = permission;
}