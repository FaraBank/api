using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRolePermissionEntity : EntityBase
{
	[UniqueIndexAttribute("RolePermission")]
	public virtual string Role { get; set; } = null!;

	[UniqueIndexAttribute("RolePermission")]
	public virtual string Permission { get; set; } = null!;
}