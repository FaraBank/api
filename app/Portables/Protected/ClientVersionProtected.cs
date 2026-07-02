using NodaTime;

namespace No1.FaraBank.Api.Portables.Protected;

public record ClientVersionProtected(
	ClientProtected Client,
	string VersionCode,
	int VersionNumber,
	string VersionKey,
	string GetLink,
	Instant Released,
	Instant? Deprecation,
	Instant? Expiration,
	IEnumerable<int> SupportedEndpointsVersions
);