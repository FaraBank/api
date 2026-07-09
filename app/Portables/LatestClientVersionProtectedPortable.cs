using No1.FaraBank.Api.Models.Client;
using NodaTime;

namespace No1.FaraBank.Api.Portables;

public record LatestClientVersionProtectedPortable(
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
	internal static LatestClientVersionProtectedPortable Create(ClientVersionEntity entity) {
		return new LatestClientVersionProtectedPortable(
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