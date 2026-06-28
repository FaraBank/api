// File: AuthorizationAspNetCoreIntegration.cs
// Namespace: No1.FaraBank.Api.Services.Security.Authz

using Microsoft.AspNetCore.Mvc;

namespace No1.FaraBank.Api.Services.Security.Authz

/// <summary>
/// Helper extension methods for cleaner usage.
/// </summary>
public static class AuthorizationHttpContextExtensions
{
	public static void SetAuthorizationRequest(
		this HttpContext context,
		string resource,
		string action,
		object? resourceObject = null) {
		var ctx = new Dictionary<string, object>();

		ctx["user"] = context.User.Claims
			.GroupBy(c => c.Type)
			.ToDictionary(g => g.Key, g => (object)g.First().Value);

		ctx["route"] = context.Request.RouteValues
			.ToDictionary(k => k.Key, v => (object)v.Value?.ToString()!);

		ctx["query"] = context.Request.Query
			.ToDictionary(k => k.Key, v => (object)v.Value.ToString());

		if (resourceObject != null) {
			ctx["resource"] = ObjectToDictionary(resourceObject);
		}

		context.Items["auth_request"] = new AuthorizationRequest {
			Resource = resource,
			Action = action,
			Context = ctx,
		};
	}

	private static Dictionary<string, object> ObjectToDictionary(object obj) {
		return obj.GetType()
			.GetProperties()
			.ToDictionary(p => p.Name, p => (object)p.GetValue(obj)!);
	}
}