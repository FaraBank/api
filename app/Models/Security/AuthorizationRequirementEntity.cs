using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationRequirementEntity : EntityBase
{
	[UniqueKeyAttribute]
	public virtual string Name { get; set; } = string.Empty;

	public virtual Type Class { get; set; } = null!;

	public virtual string Data { get; set; } = string.Empty;
}