using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Modules.AuthorizationRolePermission;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueIndex("RolePermission")]
	[TextLength(Length = FieldLengths.AuthorizationRolePermissionRole)]
	public virtual string Role { get; init; } = null!;

	[UniqueIndex("RolePermission")]
	[TextLength(Length = FieldLengths.AuthorizationRolePermissionPermission)]
	public virtual Permissions Permission { get; init; }
}