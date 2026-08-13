using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Modules.Platform;

public class PlatformEntity : EntityBase
{
	[UniqueIndex(nameof(Name))]
	public virtual string Name { get; set; } = string.Empty;
}