using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Security.Requirements;

public sealed class AuthorizationPermissionRequirement(string permission) : IAuthorizationRequirement
{
	public string Permission { get; } = permission;
}