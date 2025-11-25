namespace No1.FaraBank.Api.Config;

public static class AuthenticationServiceExtensions
{
    public static IServiceCollection ConfigAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var keycloakSettings = configuration.GetSection("authentication");
        var authServerUrl = $"{keycloakSettings["AuthServerUrl"]}/realms/{keycloakSettings["Realm"]}";
        var clientId = keycloakSettings["ClientId"];
        var clientSecret = keycloakSettings["ClientSecret"];
        services.AddAuthentication(options =>
        {
            // The default scheme is now JWT Bearer, which the mobile app will use.
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.Authority = authServerUrl;
            options.Audience = clientId; // The Audience is usually the ClientId in Keycloak
            options.RequireHttpsMetadata = false; // Set to true in production!
    
            // Optional: Configure token validation details
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = authServerUrl,
                NameClaimType = "preferred_username" // Use preferred_username for IIdentity.Name
            };
        })
        .AddOpenIdConnect("KeycloakOIDC", options =>
        {
            options.Authority = authServerUrl;
            options.ClientId = clientId;
            options.ClientSecret = clientSecret;
            options.RequireHttpsMetadata = false;
            options.ResponseType = "code";
            options.SaveTokens = true;
    
            // Scopes request user info and the user's roles
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            options.Scope.Add("roles"); 

            options.TokenValidationParameters = new TokenValidationParameters
            {
                NameClaimType = "name",
                RoleClaimType = "role"
            };
    
            options.CallbackPath = "/signin-oidc";
            options.SignedOutCallbackPath = "/signout-callback-oidc";
        });
        
        services.AddAuthorization(options =>
        {
            // Define a Fallback Policy to require authentication on all endpoints by default
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });
    }
}