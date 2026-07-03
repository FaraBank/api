using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueKeysAttribute("RolePermission")]
	public virtual AuthorizationRoleEntity Role { get; set; } = null!;

	[UniqueKeysAttribute("RolePermission")]
	public virtual AuthorizationPermissionEntity Permission { get; set; } = null!;
}