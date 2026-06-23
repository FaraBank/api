using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class SecurityRequirementEntity : EntityBase
{
	public virtual string Name { get; set; } = string.Empty;

	public virtual required Type Type { get; set; } = null!;

	public virtual string Data { get; set; } = string.Empty;
}