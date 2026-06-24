using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueKeyAttribute("RolePermission")]
	public virtual AuthorizationRoleEntity Role { get; set; } = null!;

	[UniqueKeyAttribute("RolePermission")]
	public virtual AuthorizationPermissionEntity Permission { get; set; } = null!;
}