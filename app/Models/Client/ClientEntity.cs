using No1.FaraBank.Api.Models.Core;
using NodaTime;

namespace No1.FaraBank.Api.Models.Client;

public class ClientEntity : EntityBase
{
	public Platform Platform { get; set; }

	public string Name { get; set; }

	public string Code { get; set; }

	public int Version { get; set; }

	public string Link { get; set; }

	public Instant Release { get; set; }

	public Instant Expiration { get; set; }

	public IEnumerable<ClientApiVersionSupportEntity> VersionSupports { get; set; }

	public string Changes { get; set; }

	public int OsMinSupportedVersion { get; set; }
	
	public int OsMaxSupportedVersion { get; set; }
}