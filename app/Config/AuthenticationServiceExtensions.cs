using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using No1.FaraBank.Api.Commons.Exceptions;

namespace No1.FaraBank.Api.Config;

public static class AuthenticationServiceExtensions {
    public static IServiceCollection ConfigAuthentication(this IServiceCollection services, IConfiguration configuration) {
        var authConfig = AuthenticationExtendedConfig.Get(configuration);
        services.AddAuthentication(options => {
            // The default scheme is now JWT Bearer, which the mobile app will use.
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options => {
            options.Authority = authConfig.PrivateUrl;
            options.Audience = authConfig.ClientID; // The Audience is usually the ClientId in Keycloak
            options.RequireHttpsMetadata = false; // Set to true in production!
            options.MetadataAddress = $"{authConfig.PrivateUrl}/.well-known/openid-configuration";
            options.TokenValidationParameters = new TokenValidationParameters {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidAudiences = new[] { "SwaggerUI", "account" },
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.FromMinutes(5),
                ValidIssuer = authConfig.PublicUrl,
                NameClaimType = "preferred_username", // Use preferred_username for IIdentity.Name
            };
            options.Events = new JwtBearerEvents {
                OnTokenValidated = context => {
                    if (context.Principal?.Identity is ClaimsIdentity claimsIdentity) {
                        var token = context.SecurityToken as JsonWebToken ?? throw new UnexptedNullException($"context.SecurityToken is not JsonWebToken, is {context.SecurityToken?.GetType()?.Name ?? "NULL"}");
                        ExtractRealmRoles(token, claimsIdentity);
                        ExtractResourceRoles(token, claimsIdentity, authConfig.ClientID);
                    }

                    return Task.CompletedTask;
                },
            };
        })
        .AddOpenIdConnect("KeycloakOIDC", options => {
            options.Authority = authConfig.PrivateUrl;
            options.ClientId = authConfig.ClientID;
            options.ClientSecret = authConfig.ClientSecret;
            options.MetadataAddress = $"{authConfig.PrivateUrl}/.well-known/openid-configuration";
            options.RequireHttpsMetadata = false;
            options.ResponseType = "code";
            options.SaveTokens = true;
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            options.Scope.Add("roles");
            options.TokenValidationParameters = new TokenValidationParameters {
                NameClaimType = "name",
                RoleClaimType = "role",
            };
            options.CallbackPath = "/signin-oidc";
            options.SignedOutCallbackPath = "/signout-callback-oidc";
        });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        return services;
    }

    private static void ExtractRealmRoles(JsonWebToken token, ClaimsIdentity claimsIdentity) {
        var realmAccessClaim = token.Claims.FirstOrDefault(c => c.Type == "realm_access");
        if (realmAccessClaim != null) {
            var realmAccess = JObject.Parse(realmAccessClaim.Value);
            var roles = realmAccess["roles"]?.ToObject<List<string>>();

            if (roles != null) {
                foreach (var role in roles) {
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
                }
            }
        }
    }

    private static void ExtractResourceRoles(JsonWebToken token, ClaimsIdentity claimsIdentity, string clientId) {
        var resourceAccessClaim = token.Claims.FirstOrDefault(c => c.Type == "resource_access");
        if (resourceAccessClaim != null) {
            var resourceAccess = JObject.Parse(resourceAccessClaim.Value);
            var clientRoles = resourceAccess[clientId]?["roles"]?.ToObject<List<string>>();

            if (clientRoles != null) {
                foreach (var role in clientRoles) {
                    // Add as both authority and role
                    claimsIdentity.AddClaim(new Claim("authority", role));
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
                }
            }
        }
    }
}