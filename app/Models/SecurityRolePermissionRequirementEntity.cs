using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class SecurityRolePermissionRequirementEntity : EntityBase
{
	public virtual SecurityRolePermissionEntity RolePermission { get; set; } = null!;

	public virtual SecurityRequirementEntity Requirement { get; set; } = null!;
}