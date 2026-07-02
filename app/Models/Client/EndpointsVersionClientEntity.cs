using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class EndpointsVersionClientEntity : EntityBase
{
	[UniqueKeys("Version")]
	public virtual int EndpointsVersion { get; set; }

	[UniqueKeys("Version")]
	public virtual ClientVersionEntity ClientVersion { get; set; } = null!;
}