using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueIndexAttribute("RolePermission")]
	public virtual string Role { get; set; } = null!;

	[UniqueIndexAttribute("RolePermission")]
	public virtual Permissions Permission { get; set; }
}