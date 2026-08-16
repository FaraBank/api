using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using NodaTime;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public class ClientVersionEntity : EntityBase
{
	[UniqueIndex($"{nameof(Client)}{nameof(VersionCode)},{nameof(Client)}{nameof(VersionNumber)}")]
	public virtual ClientEntity Client { get; init; } = null!;

	[UniqueIndex($"{nameof(Client)}{nameof(VersionCode)}")]
	public virtual string VersionCode { get; init; } = string.Empty;

	[UniqueIndex($"{nameof(Client)}{nameof(VersionNumber)}")]
	public virtual int VersionNumber { get; init; }

	[UniqueIndex(nameof(VersionKey))]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Blocker Code Smell", "S3237:\"value\" contextual keyword should be used", Justification = "_")]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S108:Nested blocks of code should not be left empty", Justification = "_")]
	public virtual string VersionKey {
		get => this.Client.Name + "#" + this.VersionNumber;
		protected internal set {
			// Method intentionally left empty.
		}
	}

	public virtual string DownloadLink { get; init; } = string.Empty;

	public virtual Instant Released { get; set; } = SystemClock.Instance.GetCurrentInstant();

	public virtual Instant? Deprecation { get; init; }

	public virtual Instant? Expiration { get; init; }

	public virtual IEnumerable<EndpointsVersionClientEntity> SupportedEndpoints { get; set; } = [];

	public virtual string Changes { get; set; } = string.Empty;
}