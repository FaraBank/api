using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class SecurityRoleEntity : EntityBase
{
	[UniqueColumn]
	public string Name { get; set; } = string.Empty;
}