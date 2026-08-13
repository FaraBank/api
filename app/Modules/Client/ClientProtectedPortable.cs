using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.Platform;

namespace No1.FaraBank.Api.Modules.Client;

public record ClientProtectedPortable(LatestClientVersionProtectedPortable? Latest, string Name, IEnumerable<PlatformProtectedPortable> Platforms)
{
	internal static ClientProtectedPortable Ceate(ClientEntity client) {
		return new ClientProtectedPortable(
			client.LatestVersion.If(static it => LatestClientVersionProtectedPortable.Create(it)),
			client.Name,
			client.Platforms.Select(x => x.Platform).Select(PlatformProtectedPortable.Create)
		);
	}
}