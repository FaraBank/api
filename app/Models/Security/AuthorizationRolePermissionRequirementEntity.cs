using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRolePermissionRequirementEntity : EntityBase
{
	public virtual AuthorizationRolePermissionEntity RolePermission { get; set; } = null!;

	public virtual AuthorizationRequirementEntity Requirement { get; set; } = null!;
}