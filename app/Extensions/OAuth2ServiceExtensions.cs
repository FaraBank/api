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
	public static IServiceCollection ConfigAuthentication(this IServiceCollection services, AuthConfig authConfig) {
		services.AddAuthentication(options => {
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		})
			.AddJwtBearer(options => {
				options.Authority = authConfig.PrivateRealmUrl;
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
							if (!authConfig.Clients.Contains(token.Azp, StringComparer.Ordinal)) {
								Log.Logger.Warning("Token rejected. Client {Client} is not in the valid clients.", token.Azp);
								context.Fail($"Client `{token.Azp}` is not a valid client.");
								return Task.CompletedTask;
							}

							ExtractRealmRoles(token, claimsIdentity);
							ExtractResourceRoles(token, claimsIdentity, authConfig.Clients);
						}

						return Task.CompletedTask;
					},
				};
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

	private static void ExtractResourceRoles(JsonWebToken token, ClaimsIdentity claimsIdentity, IEnumerable<string> clients) {
		Claim? resourceAccessClaim = token.Claims.FirstOrDefault(c => c.Type == "resource_access");
		if (resourceAccessClaim != null) {
			JsonObject resourceAccess = JsonNode.Parse(resourceAccessClaim.Value)?.AsObject() ?? throw new InvalidOperationException("resource_access claim is not a JSON object.");
			IEnumerable<string> clientRoles = clients
				.SelectMany(client => resourceAccess[client]?["roles"]?.Deserialize<List<string>>() ?? [])
				.Distinct();

			foreach (string role in clientRoles) {
				// Add as both authority and role
				claimsIdentity.AddClaim(new Claim("authority", role));
				claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
			}
		}
	}
}