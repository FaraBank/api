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
using System.Text.RegularExpressions;
using static No1.FaraBank.Api.Controllers.Core.VersionedAudiencedEndpoint;

namespace No1.FaraBank.Api.Extensions;

internal static partial class ProgramSwaggerExtensions
{
	private static readonly string[] OAuth2Scopes = ["openid", "profile", "email",];

	internal static void EnableSwagger(this WebApplicationBuilder builder, OAuth2Config authConfig) {
		Assembly thisAssembly = Assembly.GetExecutingAssembly();

		string buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.Otherwise("Unavailable") ?? "Undefined";
		string buildHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildHash"))?.Value?.Otherwise("Unavailable") ?? "Undefined";
		string commitHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("CommitHash"))?.Value?.Otherwise("Unavailable") ?? "Undefined";

		builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();
		builder.Services.AddSwaggerGen(options => {
			string desc = $"Built at [**{buildInstant} (UTC)**]. Build hash: [***{buildHash.Trim()}***], Commit hash: [***{commitHash.Trim()}***].";
			options.SwaggerDoc("_", new OpenApiInfo {
				Title = "Default",
				Version = "_",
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
				string @namespace = descriptor.ControllerTypeInfo.Namespace!;
				string controller = descriptor.ControllerTypeInfo.Name.StripEnd("Controller");

				VersionedAudiencedEndpoint? version = Versions.FirstOrDefault(v => v.Name == docName);

				if (version.HasValue()) {
					bool namespaceMatched = NamespaceVersionKeyMatch(@namespace, version);
					string[] words = SplitPascalRegex().Split(controller);
					bool controllerMatched = words.Any(x => string.Equals(x, version.Audience.ToString()));

					return namespaceMatched && controllerMatched;
				}

				// Default. When there is no related version.
				return !Versions.Any(v => NamespaceVersionKeyMatch(@namespace, v));
			});

			options.IncludeXmlComments(thisAssembly);
			options.SchemaFilter<EntitySchemaFilter>();
			options.ParameterFilter<InstantParameterFilter>();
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
			options.SwaggerEndpoint("/swagger/_/swagger.json", "Default");
			foreach (string versionName in Versions.Select(v => v.Name)) {
				options.SwaggerEndpoint($"/swagger/{versionName}/swagger.json", versionName);
			}
		});
	}

	private static bool NamespaceVersionKeyMatch(string @namespace, VersionedAudiencedEndpoint version) {
		return @namespace.Split('.').Any(namespacePart => string.Equals(namespacePart, $"Version{version.Version}", StringComparison.InvariantCultureIgnoreCase));
	}

	[GeneratedRegex(@"(?<!^)(?=[A-Z])")]
	private static partial Regex SplitPascalRegex();
}