using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Client;

public class ClientApiVersionSupportEntity : EntityBase
{
	public ClientVersionEntity ClientVersion { get; set; }
}