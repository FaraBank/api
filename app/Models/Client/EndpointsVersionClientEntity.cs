using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class EndpointsVersionClientEntity : EntityBase
{
	[UniqueIndexAttribute("Version")]
	public virtual int EndpointsVersion { get; set; }

	[UniqueIndexAttribute("Version")]
	public virtual ClientVersionEntity ClientVersion { get; set; } = null!;
}