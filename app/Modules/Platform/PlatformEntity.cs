using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;

namespace No1.FaraBank.Api.Modules.Platform;

public class PlatformEntity : EntityBase
{
	[UniqueIndex(nameof(Name))]
	[TextLength(Length = FieldLengths.PlatformName)]
	public virtual string Name { get; init; } = string.Empty;
}