using No1.FaraBank.Api.Modules.Client;
using NodaTime;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public record ClientVersionProtected(
	ClientProtectedPortable Client,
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
	internal static ClientVersionProtected Create(ClientVersionEntity entity) {
		return new ClientVersionProtected(
			ClientProtectedPortable.Ceate(entity.Client),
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