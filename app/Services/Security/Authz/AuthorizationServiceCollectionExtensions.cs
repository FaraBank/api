// File: AuthorizationAspNetCoreIntegration.cs
// Namespace: No1.FaraBank.Api.Services.Security.Authz

using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Authz

/// <summary>
/// Minimal setup extensions.
/// </summary>
public static class AuthorizationServiceCollectionExtensions
{
	public static IServiceCollection AddExpressionAuthorization(this IServiceCollection services) {
		services.AddSingleton<IPolicyProvider, InMemoryPolicyProvider>();
		services.AddSingleton<IExpressionEvaluator, SimpleExpressionEvaluator>();
		services.AddScoped<IAuthorizationService, AuthorizationService>();

		return services;
	}

	public static IApplicationBuilder UseExpressionAuthorization(this IApplicationBuilder app) {
		return app.UseMiddleware<AuthorizationMiddleware>();
	}
}