using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.ClientPlatform;
using No1.FaraBank.Api.Modules.ClientVersion;

namespace No1.FaraBank.Api.Modules.Client;

public class ClientEntity : EntityBase
{
	public virtual IEnumerable<ClientPlatformEntity> Platforms { get; set; } = [];

	[UniqueIndex(nameof(Name))]
	[TextLength(Length = FieldLengths.ClientName)]
	public virtual string Name { get; init; } = string.Empty;

	public virtual ClientVersionEntity? LatestVersion { get; set; }
}