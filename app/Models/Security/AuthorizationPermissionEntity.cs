using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationPermissionEntity : EntityBase
{
	[UniqueKeyAttribute]
	public virtual string Name { get; set; } = string.Empty;
}