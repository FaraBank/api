using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Security;

public class RolePermissionEntity : EntityBase
{
	public RoleEntity? Role { get; set; }

	public PermissionEntity? Permission { get; set; }
}