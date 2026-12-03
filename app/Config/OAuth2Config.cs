using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record OAuth2Config(
	string Realm,
	string ClientID,
	string ClientSecret,
	string PublicRealmUrl,
	string PrivateRealmUrl,
	string HealthUrl,
	string[] Issuers,
	bool RequiresSecureMetadata,
	IEnumerable<string> Audiences
) : IConfig
{
	public static OAuth2Config Get(IConfiguration configuration) {
		return configuration.GetSection(nameof(OAuth2Config)).Get<OAuth2Config>()!;
	}
}