using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using NodaTime;

namespace No1.FaraBank.Api.Models.Client;

public class ClientVersionEntity : EntityBase
{
	[UniqueKey($"{nameof(Client)},{nameof(VersionCode)}")]
	[UniqueKey($"{nameof(Client)},{nameof(VersionNumber)}")]
	public virtual ClientEntity Client { get; set; } = null!;

	[UniqueKey($"{nameof(Client)},{nameof(VersionCode)}")]
	public virtual string VersionCode { get; set; } = string.Empty;

	[UniqueKey($"{nameof(Client)},{nameof(VersionNumber)}")]
	public virtual int VersionNumber { get; set; }

	[UniqueKey]
	public virtual string VersionKey => this.Client.Name + "_" + this.VersionNumber;

	public virtual string Link { get; set; } = string.Empty;

	public virtual Instant Released { get; set; }

	public virtual Instant? Expiration { get; set; }

	public virtual IEnumerable<EndpointsVersionClientEntity> SupportedEndpoints { get; set; } = [];

	public virtual string Changes { get; set; } = string.Empty;
}