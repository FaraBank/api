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
		HealthConfig healthConfig = builder.Configuration.GetNeededConfig<HealthConfig>();
		if (healthConfig.Enabled) {
			NHibernateExtendedConfig nhibernateConfig = builder.Configuration.GetNeededConfig<NHibernateExtendedConfig>();
			OAuth2Config authConfig = builder.Configuration.GetNeededConfig<OAuth2Config>();
			IHealthChecksBuilder health = builder.Services.AddHealthChecks();
			health.AddNpgSql(nhibernateConfig.ConnectionString, name: "PostgreSQL");
			health.AddUrlGroup(new Uri(authConfig.HealthUrl), "KeyCloak");
			health.AddOpenSearch(builder);
		}
	}

	internal static void UseHealth(this WebApplication app) {
		HealthConfig healthConfig = app.Configuration.GetNeededConfig<HealthConfig>();
		if (healthConfig.Enabled) {
			app.UseHealthChecks(healthConfig.Url, new HealthCheckOptions { Predicate = _ => true, ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse, });
			app.MapHealthChecks(healthConfig.Url).Secure(healthConfig);
		}
	}

	private static void AddOpenSearch(this IHealthChecksBuilder health, WebApplicationBuilder builder) {
		OpenSearchConfig openSearchConfig = builder.Configuration.GetNeededConfig<OpenSearchConfig>();
		if (openSearchConfig.HealthUrl.IsUsable()) {
			health.AddCheck<OpenSearchHealthCheck>("OpenSearch");
		}
	}

	private static void Secure(this IEndpointConventionBuilder builder, HealthConfig healthConfig) {
		if (healthConfig.NeedsPermission) {
			builder.RequireAuthorization(new AuthorizationPermissionAttribute(Permissions.ProtectedHealthRead));
		}

		if (healthConfig.AuthorizationExpression.IsUsable()) {
			builder.WithMetadata(new AuthorizationExpressionAttribute(healthConfig.AuthorizationExpression));
		}
	}
}