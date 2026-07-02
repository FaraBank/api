using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class EndpointsVersionClientEntity : EntityBase
{
	[UniqueKey("Version")]
	public int EndpointsVersion { get; set; }

	[UniqueKey("Version")]
	public virtual ClientVersionEntity ClientVersion { get; set; } = null!;
}