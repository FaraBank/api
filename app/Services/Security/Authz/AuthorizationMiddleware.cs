// File: AuthorizationAspNetCoreIntegration.cs
// Namespace: No1.FaraBank.Api.Services.Security.Authz

using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Authz

/// <summary>
/// Middleware entry point for expression-based authorization.
/// </summary>
public class AuthorizationMiddleware
{
	private readonly RequestDelegate next;

	public AuthorizationMiddleware(RequestDelegate next) {
		this.next = next;
	}

	public async Task InvokeAsync(HttpContext context, IAuthorizationService authz) {
		// Skip if endpoint has [AllowAnonymous]
		var endpoint = context.GetEndpoint();
		if (endpoint?.Metadata?.GetMetadata<AllowAnonymousAttribute>() != null) {
			await this.next(context);
			return;
		}

		var authRequest = context.Items["auth_request"] as AuthorizationRequest;

		// If nothing was explicitly set, allow pass-through (or you can enforce deny-by-default)
		if (authRequest == null) {
			await this.next(context);
			return;
		}

		var result = authz.Authorize(authRequest);

		if (!result.Succeeded) {
			context.Response.StatusCode = StatusCodes.Status403Forbidden;
			await context.Response.WriteAsync(result.Reason ?? "Forbidden");
			return;
		}

		await this.next(context);
	}
}