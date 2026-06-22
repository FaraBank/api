using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Security;

public class RoleEntity : EntityBase
{
	public string Key { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;
}