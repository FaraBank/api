using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Modules.ClientVersion;
using Serilog;
using Swashbuckle.AspNetCore.Filters;
using System.Configuration;
using System.Net;
using System.Reflection;
using static No1.FaraBank.Api.Controllers.Core.VersionedAudiencedEndpoint;

namespace No1.FaraBank.Api.Extensions;

internal static class ProgramSwaggerExtensions
{
	private const string DefaultDocument = "_";

	private static readonly string[] OAuth2Scopes = ["openid", "profile", "email",];

	internal static void EnableSwagger(this WebApplicationBuilder builder, OAuth2Config authConfig) {
		Assembly thisAssembly = Assembly.GetExecutingAssembly();

		string buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.Otherwise("Unavailable") ?? "Undefined";
		string buildHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildHash"))?.Value?.Otherwise("Unavailable") ?? "Undefined";
		string commitHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("CommitHash"))?.Value?.Otherwise("Unavailable") ?? "Undefined";

		builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();
		builder.Services.AddSwaggerGen(options => {
			string desc = $"Built at [**{buildInstant} (UTC)**]. Build hash: [***{buildHash.Trim()}***], Commit hash: [***{commitHash.Trim()}***].";
			options.SwaggerDoc(DefaultDocument, new OpenApiInfo {
				Title = "Default",
				Version = DefaultDocument,
				Description = desc,
			});

			foreach (VersionedAudiencedEndpoint version in Versions) {
				options.SwaggerDoc(version.Name, new OpenApiInfo {
					Title = $"FaraBank Version {version.Version} for {version.Audience}",
					Version = version.UrlPrefix,
					Description = desc,
				});
			}

			options.DocInclusionPredicate((docName, apiDesc) => {
				ControllerActionDescriptor descriptor = NullExpressionException.Exec(() => apiDesc.ActionDescriptor as ControllerActionDescriptor);
				string controller = descriptor.ControllerTypeInfo.Name;
				VersionedAudiencedEndpoint? version = Versions.FirstOrDefault(v => v.Matches(controller));

				// Controllers without a version in their name go to the default document.
				return docName == (version?.Name ?? DefaultDocument);
			});

			options.EnableAnnotations(); // [SwaggerOperation]
			options.IncludeXmlComments(thisAssembly);
			options.SchemaFilter<EntitySchemaFilter>();
			options.ParameterFilter<InstantParameterFilter>();
			options.RequestBodyFilter<InstantFormFilter>();
			options.OperationFilter<MultipleExamplesOperationFilter>();
			options.OperationFilter<SwaggerClientVersionOperationFilter>();
			options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
			options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
			options.OperationFilter<SecurityRequirementsOperationFilter>();
			OpenApiSecurityScheme securityScheme = new() {
				Type = SecuritySchemeType.OAuth2,
				Flows = new OpenApiOAuthFlows {
					AuthorizationCode = new OpenApiOAuthFlow {
						AuthorizationUrl = new Uri($"{authConfig.PublicRealmUrl}/protocol/openid-connect/auth"),
						TokenUrl = new Uri($"{authConfig.PublicRealmUrl}/protocol/openid-connect/token"),
						Scopes = new Dictionary<string, string> {
							{ "openid", "OpenID Connect" },
							{ "profile", "User Profile" },
							{ "email", "Email Address" },
						},
					},
				},
			};
			options.AddSecurityDefinition("oauth2", securityScheme);
			options.AddSecurityRequirement(document => new OpenApiSecurityRequirement {
				{
					new OpenApiSecuritySchemeReference("oauth2", document),
					OAuth2Scopes.ToList()
				},
			});
		});
	}

	internal static void EnableSwagger(this WebApplication app, OAuth2Config authConfig, SwaggerConfig swaggerConfig) {
		app.Use(async (context, next) => {
			if (context.Request.Path.StartsWithSegments("/swagger")) {
				if (swaggerConfig.AllowedNetworks.IsUsable()) {
					IPAddress? remoteIp = context.Connection.RemoteIpAddress;

					if (remoteIp is null || !swaggerConfig.AllowedNetworks.Any(ip => ip.Contains(remoteIp))) {
						context.Response.StatusCode = StatusCodes.Status403Forbidden;
						await context.Response.WriteAsync("Forbidden");
						return;
					}
				} else {
					if (app.Environment.IsProduction()) {
						throw new ConfigurationErrorsException("No allowed IP is specified for accessing swagger on production.");
					}

					Log.Warning("No allowed IP is specified for accessing swagger.");
				}
			}

			await next();
		});
		app.UseSwagger();
		app.UseSwaggerUI(options => {
			options.OAuthClientId(authConfig.ClientID);
			options.OAuthClientSecret(authConfig.ClientSecret); // Optional
			options.OAuthRealm(authConfig.Realm);
			options.OAuthAppName("SwaggerUI");
			options.OAuthUsePkce();
			options.SwaggerEndpoint($"/swagger/{DefaultDocument}/swagger.json", "Default");
			foreach (string versionName in Versions.Select(v => v.Name)) {
				options.SwaggerEndpoint($"/swagger/{versionName}/swagger.json", versionName);
			}
		});

		// Excluded from the docs: DocInclusionPredicate only supports controller actions.
		app.MapGet("/", () => Results.Redirect("/swagger"))
			.AllowAnonymous()
			.ExcludeFromDescription();
	}
}