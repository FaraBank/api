using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class ClientPlatformEntity : EntityBase
{
	[UniqueKeys($"{nameof(Client)}{nameof(Platform)}")]
	public virtual ClientEntity Client { get; set; } = null!;

	[UniqueKeys($"{nameof(Client)}{nameof(Platform)}")]
	public virtual PlatformEntity Platform { get; set; } = null!;
}