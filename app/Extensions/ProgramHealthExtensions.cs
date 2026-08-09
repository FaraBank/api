using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.OpenSearchCommons;

namespace No1.FaraBank.Api.Extensions;

internal static class ProgramHealthExtensions
{
	internal static void EnableHealth(this WebApplicationBuilder builder) {
		var healthConfig = builder.Configuration.GetNeededConfig<HealthConfig>();
		if (healthConfig.Enabled) {
			var nhibernateConfig = builder.Configuration.GetNeededConfig<NHibernateExtendedConfig>();
			var authConfig = builder.Configuration.GetNeededConfig<OAuth2Config>();
			var health = builder.Services.AddHealthChecks();
			health.AddNpgSql(nhibernateConfig.ConnectionString, name: "PostgreSQL");
			health.AddUrlGroup(new Uri(authConfig.HealthUrl), name: "KeyCloak");
			health.AddOpenSearch(builder);
		}
	}

	internal static void UseHealth(this WebApplication app) {
		var healthConfig = app.Configuration.GetNeededConfig<HealthConfig>();
		if (healthConfig.Enabled) {
			app.UseHealthChecks(healthConfig.Url, new HealthCheckOptions() { Predicate = _ => true, ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse });
			app.MapHealthChecks(healthConfig.Url).Secure(healthConfig);
		}
	}

	private static void AddOpenSearch(this IHealthChecksBuilder health, WebApplicationBuilder builder) {
		var openSearchConfig = builder.Configuration.GetNeededConfig<OpenSearchConfig>();
		if (openSearchConfig.HealthUrl.IsUsable()) {
			health.AddCheck<OpenSearchHealthCheck>("OpenSearch");
		}
	}

	private static void Secure(this IEndpointConventionBuilder builder, HealthConfig healthConfig) {
		if (healthConfig.NeededPermission) {
			builder.RequireAuthorization(new AuthorizationPermissionAttribute(Permissions.ProtectedHealthRead));
		}

		if (healthConfig.AuthorizationExpression.IsUsable()) {
			builder.WithMetadata(new AuthorizationExpressionAttribute(healthConfig.AuthorizationExpression));
		}
	}
}