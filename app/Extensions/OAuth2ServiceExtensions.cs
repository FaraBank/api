using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Config;
using Serilog;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace No1.FaraBank.Api.Extensions;

public static class OAuth2ServiceExtensions
{
	[SuppressMessage("Major Code Smell", "S2629:Logging templates should be constant", Justification = "<>")]
	public static IServiceCollection ConfigAuthentication(this IServiceCollection services, AuthConfig authConfig, SwaggerConfig swaggerConfig) {
		services.AddAuthentication(options => {
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		})
			.AddJwtBearer(options => {
				options.Authority = authConfig.PrivateRealmUrl;
				options.Audience = swaggerConfig.ClientID;
				options.RequireHttpsMetadata = authConfig.RequiresSecureMetadata;
				options.MetadataAddress = $"{authConfig.PrivateRealmUrl}/.well-known/openid-configuration";
				options.TokenValidationParameters = new TokenValidationParameters {
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidAudiences = authConfig.Audiences,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ClockSkew = TimeSpan.FromMinutes(5),

					// ValidIssuer alone would also accept the issuer from the private realm metadata.
					IssuerValidator = (issuer, _, _) => ValidateIssuer(issuer, authConfig.PublicRealmUrl),
					NameClaimType = "preferred_username", // Use preferred_username for IIdentity.Name
				};
				options.Events = new JwtBearerEvents {
					OnAuthenticationFailed = context => {
						Log.Logger.Warning($"Authentication failed. {context.Exception}");
						return Task.CompletedTask;
					},
					OnTokenValidated = context => {
						if (context.Principal?.Identity is ClaimsIdentity claimsIdentity) {
							JsonWebToken token = context.SecurityToken as JsonWebToken ?? throw new NullExpressionException($"context.SecurityToken is not JsonWebToken, is {context.SecurityToken?.GetType()?.Name ?? "NULL"}");
							ExtractRealmRoles(token, claimsIdentity);
							ExtractResourceRoles(token, claimsIdentity, swaggerConfig.ClientID);
						}

						return Task.CompletedTask;
					},
				};
			})
			.AddOpenIdConnect("KeycloakOIDC", options => {
				options.Authority = authConfig.PrivateRealmUrl;
				options.ClientId = swaggerConfig.ClientID;
				options.ClientSecret = authConfig.ClientSecret;
				options.MetadataAddress = $"{authConfig.PrivateRealmUrl}/.well-known/openid-configuration";
				options.RequireHttpsMetadata = authConfig.RequiresSecureMetadata;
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

		services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

		return services;
	}

	private static string ValidateIssuer(string issuer, string publicRealmUrl) {
		if (string.Equals(issuer, publicRealmUrl, StringComparison.Ordinal)) {
			return issuer;
		}

		throw new SecurityTokenInvalidIssuerException($"Issuer `{issuer}` is not the public realm url `{publicRealmUrl}`.") { InvalidIssuer = issuer, };
	}

	private static void ExtractRealmRoles(JsonWebToken token, ClaimsIdentity claimsIdentity) {
		Claim? realmAccessClaim = token.Claims.FirstOrDefault(c => c.Type == "realm_access");
		if (realmAccessClaim != null) {
			JsonObject realmAccess = JsonNode.Parse(realmAccessClaim.Value)?.AsObject() ?? throw new InvalidOperationException("realm_access claim is not a JSON object.");
			List<string>? roles = realmAccess["roles"]?.Deserialize<List<string>>();

			if (roles != null) {
				foreach (string role in roles) {
					claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
				}
			}
		}
	}

	private static void ExtractResourceRoles(JsonWebToken token, ClaimsIdentity claimsIdentity, string clientId) {
		Claim? resourceAccessClaim = token.Claims.FirstOrDefault(c => c.Type == "resource_access");
		if (resourceAccessClaim != null) {
			JsonObject resourceAccess = JsonNode.Parse(resourceAccessClaim.Value)?.AsObject() ?? throw new InvalidOperationException("resource_access claim is not a JSON object.");
			List<string>? clientRoles = resourceAccess[clientId]?["roles"]?.Deserialize<List<string>>();

			if (clientRoles != null) {
				foreach (string role in clientRoles) {
					// Add as both authority and role
					claimsIdentity.AddClaim(new Claim("authority", role));
					claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
				}
			}
		}
	}
}