namespace No1.FaraBank.Api.Config;

public record AuthenticationExtendedConfig(
	string Realm,
	string ClientID,
	string ClientSecret,
	string PublicUrl,
	string PrivateUrl,
	string HealthUrl,
	bool RequiresSecureMetadata,
	IEnumerable<string> Audiences
)
{
	public static AuthenticationExtendedConfig Get(IConfiguration configuration) => configuration.GetSection(nameof(AuthenticationExtendedConfig)).Get<AuthenticationExtendedConfig>()!;
}