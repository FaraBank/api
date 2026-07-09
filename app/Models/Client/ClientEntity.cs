using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class ClientEntity : EntityBase
{
	public virtual IEnumerable<ClientPlatformEntity> Platforms { get; set; } = [];

	[UniqueIndexAttribute(nameof(Name))]
	public virtual string Name { get; set; } = string.Empty;

	public virtual ClientVersionEntity? LatestVersion { get; set; }
}