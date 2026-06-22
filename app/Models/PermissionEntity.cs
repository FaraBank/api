using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Security;

public class PermissionEntity : EntityBase
{
	public string Key { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;
}