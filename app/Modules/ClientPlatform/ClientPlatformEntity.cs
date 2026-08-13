using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.Platform;

namespace No1.FaraBank.Api.Modules.ClientPlatform;

public class ClientPlatformEntity : EntityBase
{
	[UniqueIndex($"{nameof(Client)}{nameof(Platform)}")]
	public virtual ClientEntity Client { get; set; } = null!;

	[UniqueIndex($"{nameof(Client)}{nameof(Platform)}")]
	public virtual PlatformEntity Platform { get; set; } = null!;
}