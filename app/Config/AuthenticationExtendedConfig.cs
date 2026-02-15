using System.Configuration;

namespace No1.FaraBank.Api.Config;

public record AuthenticationExtendedConfig(string Realm, string ClientID, string ClientSecret, string PublicUrl, string PrivateUrl) {
    public static AuthenticationExtendedConfig Get(IConfiguration configuration) {
        return configuration.GetSection(nameof(AuthenticationExtendedConfig)).Get<AuthenticationExtendedConfig>()!;
    }
}