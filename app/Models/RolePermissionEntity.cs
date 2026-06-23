using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class RolePermissionEntity : EntityBase
{
	public virtual string Role { get; set; } = string.Empty;

	public virtual string Permission { get; set; } = string.Empty;
}