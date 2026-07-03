using No1.FaraBank.Api.Models.Client;

namespace No1.FaraBank.Api.Portables.Protected;

public record ClientProtected(LatestClientVersionProtected? Latest, string Name, IEnumerable<PlatformProtected> Platforms)
{
	internal static ClientProtected Ceate(ClientEntity client) {
		return new ClientProtected(
			client.LatestVersion.If(static it => LatestClientVersionProtected.Create(it)),
			client.Name,
			client.Platforms.Select(x => x.Platform).Select(PlatformProtected.Create)
		);
	}
}