using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class PolicyRequirementEntity : EntityBase
{
	public virtual string Policy { get; set; } = string.Empty;

	public virtual required SecurityRequirementEntity Requirement { get; set; } = null!;
}