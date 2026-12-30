using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using NodaTime;
using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public class ClientVersionEntity : EntityBase
{
	[UniqueIndex($"{nameof(Client)}{nameof(VersionCode)},{nameof(Client)}{nameof(VersionNumber)}")]
	public virtual ClientEntity Client { get; init; } = null!;

	[UniqueIndex($"{nameof(Client)}{nameof(VersionCode)}")]
	[TextLength(Length = FieldLengths.ClientVersionVersionCode)]
	public virtual string VersionCode { get; init; } = string.Empty;

	[UniqueIndex($"{nameof(Client)}{nameof(VersionNumber)}")]
	public virtual int VersionNumber { get; init; }

	[UniqueIndex(nameof(VersionKey))]
	[SuppressMessage("Blocker Code Smell", "S3237:\"value\" contextual keyword should be used", Justification = "_")]
	[SuppressMessage("Major Code Smell", "S108:Nested blocks of code should not be left empty", Justification = "_")]
	[TextLength(Length = FieldLengths.ClientVersionVersionKey)]
	public virtual string VersionKey {
		get => Client.Name + "#" + VersionNumber;
		protected internal init {
			// Method intentionally left empty.
		}
	}

	[TextLength(Length = FieldLengths.ClientVersionDownloadLink)]
	public virtual string DownloadLink { get; init; } = string.Empty;

	public virtual Instant Released { get; set; } = SystemClock.Instance.GetCurrentInstant();

	public virtual Instant? Deprecation { get; init; }

	public virtual Instant? Expiration { get; init; }

	public virtual IEnumerable<EndpointsVersionClientEntity> SupportedEndpoints { get; set; } = [];

	[TextLength(Length = FieldLengths.ClientVersionChanges)]
	public virtual string Changes { get; set; } = string.Empty;
}