using No1.FaraBank.Api.Models.Client;

namespace No1.FaraBank.Api.Portables;

public record ClientProtected(LatestClientVersionProtectedPortable? Latest, string Name, IEnumerable<PlatformProtectedPortable> Platforms)
{
	internal static ClientProtected Ceate(ClientEntity client) {
		return new ClientProtected(
			client.LatestVersion.If(static it => LatestClientVersionProtectedPortable.Create(it)),
			client.Name,
			client.Platforms.Select(x => x.Platform).Select(PlatformProtectedPortable.Create)
		);
	}
}