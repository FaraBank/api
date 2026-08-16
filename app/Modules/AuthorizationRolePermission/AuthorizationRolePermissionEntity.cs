using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Modules.AuthorizationRolePermission;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueIndex("RolePermission")]
	public virtual string Role { get; init; } = null!;

	[UniqueIndex("RolePermission")]
	public virtual Permissions Permission { get; init; }
}