using No1.FaraBank.Api.Models.Client;
using NodaTime;

namespace No1.FaraBank.Api.Portables.Protected;

public record LatestClientVersionProtected(
	string VersionCode,
	int VersionNumber,
	string VersionKey,
	string GetLink,
	Instant Released,
	Instant? Deprecation,
	Instant? Expiration,
	IEnumerable<int> SupportedEndpointsVersions
)
{
	internal static LatestClientVersionProtected Create(ClientVersionEntity entity) {
		return new LatestClientVersionProtected(
			entity.VersionCode,
			entity.VersionNumber,
			entity.VersionKey,
			entity.DownloadLink,
			entity.Released,
			entity.Deprecation,
			entity.Expiration,
			entity.SupportedEndpoints.Select(x => x.EndpointsVersion)
		);
	}
}