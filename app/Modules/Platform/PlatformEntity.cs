using No1.FaraBank.Api.Data.Attributes;

namespace No1.FaraBank.Api.Modules.Platform;

public class PlatformEntity : EntityBase
{
	[UniqueIndex(nameof(Name))]
	public virtual string Name { get; init; } = string.Empty;
}