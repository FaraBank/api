using FluentNHibernate.Conventions;
using Microsoft.OpenApi.Models;
using No1.Commons.Extensions;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;

namespace No1.FaraBank.Api.Config;

internal static class ProgramSwaggerExtensions
{
	private static readonly string[] OAuth2Scopes = ["openid", "profile", "email"];

	internal static void EnableSwagger(this WebApplicationBuilder builder, AuthenticationExtendedConfig authConfig) {
		var thisAssembly = Assembly.GetExecutingAssembly();

		var buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
		var buildHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildHash"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
		var commitHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("CommitHash"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";

		builder.Services.AddSwaggerGen(options => {
			options.SwaggerDoc("v1", new OpenApiInfo {
				Title = "FaraBank",
				Description = $"Built at [**{buildInstant} (UTC)**]. Build hash: [***{buildHash}***], Commit hash: [***{commitHash}***].",
			});
			options.IncludeXmlComments(thisAssembly);

			options.OperationFilter<AddHeaderOperationFilter>("correlationId", "Correlation Id for the request", false);
			options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
			options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
			options.OperationFilter<SecurityRequirementsOperationFilter>();
			options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme {
				Type = SecuritySchemeType.OAuth2,
				Flows = new OpenApiOAuthFlows {
					AuthorizationCode = new OpenApiOAuthFlow {
						AuthorizationUrl = new Uri($"{authConfig.PublicUrl}/protocol/openid-connect/auth"),
						TokenUrl = new Uri($"{authConfig.PublicUrl}/protocol/openid-connect/token"),
						Scopes = new Dictionary<string, string> {
							{ "openid", "OpenID Connect" },
							{ "profile", "User Profile" },
							{ "email", "Email Address" },
						},
					},
				},
			});
			options.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
				{
					new OpenApiSecurityScheme
					{
						Reference = new OpenApiReference
						{
							Type = ReferenceType.SecurityScheme,
							Id = "oauth2",
						},
					},
					OAuth2Scopes
				},
			});
		});
	}

	internal static void EnableSwaggerUI(this WebApplication app, AuthenticationExtendedConfig authConfig) {
		app.UseSwaggerUI(options => {
			options.OAuthClientId(authConfig.ClientID);
			options.OAuthClientSecret(authConfig.ClientSecret); // Optional
			options.OAuthRealm(authConfig.Realm);
			options.OAuthAppName("SwaggerUI");
			options.OAuthUsePkce();
		});
	}
}