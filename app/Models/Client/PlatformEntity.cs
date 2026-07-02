using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class PlatformEntity : EntityBase
{
	[UniqueKey]
	public virtual string Name { get; set; } = string.Empty;
}