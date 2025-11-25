namespace No1.FaraBank.Api.Config;

public static class AuthenticationServiceExtensions
{
    public static IServiceCollection ConfigAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var keycloakSettings = configuration.GetSection("authentication");
        var authServerUrl = $"{keycloakSettings["AuthServerUrl"]}/realms/{keycloakSettings["Realm"]}";
        var clientId = keycloakSettings["ClientId"];
        var clientSecret = keycloakSettings["ClientSecret"]; // Re
    }
}