using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Security;

public class RolePolicyEntity : EntityBase
{
	public RoleEntity? Role { get; set; }

	public Type? PolicyClass { get; set; }

	public string PolicyConfig { get; set; } = string.Empty;
}