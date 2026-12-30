using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record AuthConfig(
	string Realm,
	string ClientSecret,
	string PublicRealmUrl,
	string PrivateRealmUrl,
	string HealthUrl,
	bool RequiresSecureMetadata,
	IEnumerable<string> Audiences,
	IEnumerable<string> Clients
) : IConfig
{
	public static AuthConfig Get(IConfiguration configuration) {
		return configuration.GetSection(nameof(AuthConfig)).Get<AuthConfig>()!;
	}
}