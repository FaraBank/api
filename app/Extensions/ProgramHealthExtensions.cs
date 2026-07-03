using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Config;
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
			app.MapHealthChecks(healthConfig.Url).RequireAuthorization(GenerateRequirements(healthConfig));
		}
	}

	private static void AddOpenSearch(this IHealthChecksBuilder health, WebApplicationBuilder builder) {
		var openSearchConfig = builder.Configuration.GetNeededConfig<OpenSearchConfig>();
		if (openSearchConfig.HealthUrl.IsUsable()) {
			health.AddCheck<OpenSearchHealthCheck>("OpenSearch");
		}
	}

	private static AuthorizeAttribute[] GenerateRequirements(HealthConfig healthConfig) {
		List<AuthorizeAttribute> requirements = [];

		if (healthConfig.NeededPermission.IsUsable()) {
			requirements.Add(new AuthorizationPermissionAttribute(healthConfig.NeededPermission));
		}

		if (healthConfig.AuthorizationExpression.IsUsable()) {
			requirements.Add(new AuthorizationExpressionAttribute(healthConfig.AuthorizationExpression));
		}

		return [.. requirements];
	}
}