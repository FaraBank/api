using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class SecurityRolePermissionEntity : EntityBase
{
	public virtual SecurityRoleEntity Role { get; set; } = null!;

	public virtual SecurityPermissionEntity Permission { get; set; } = null!;
}