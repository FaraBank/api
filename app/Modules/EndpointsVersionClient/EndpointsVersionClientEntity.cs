using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.ClientVersion;

namespace No1.FaraBank.Api.Modules.EndpointsVersionClient;

public class EndpointsVersionClientEntity : EntityBase
{
	[UniqueIndex("Version")]
	public virtual int EndpointsVersion { get; set; }

	[UniqueIndex("Version")]
	public virtual ClientVersionEntity ClientVersion { get; set; } = null!;
}