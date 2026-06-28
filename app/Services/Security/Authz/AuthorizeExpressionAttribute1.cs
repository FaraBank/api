// File: AuthorizationAspNetCoreIntegration.cs
// Namespace: No1.FaraBank.Api.Services.Security.Authz

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace No1.FaraBank.Api.Services.Security.Authz

/// <summary>
/// Attribute for controllers/actions.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeExpressionAttribute : Attribute, IAsyncAuthorizationFilter
{
	public string Resource { get; }

	public string Action { get; }

	public string[] ContextKeys { get; }

	public AuthorizeExpressionAttribute(string resource, string action, params string[] contextKeys) {
		Resource = resource;
		Action = action;
		ContextKeys = contextKeys ?? Array.Empty<string>();
	}

	public Task OnAuthorizationAsync(AuthorizationFilterContext context) {
		var http = context.HttpContext;

		var authzRequest = new AuthorizationRequest {
			Resource = Resource,
			Action = Action,
			Context = BuildContext(http),
		};

		http.Items["auth_request"] = authzRequest;

		return Task.CompletedTask;
	}

	private Dictionary<string, object> BuildContext(HttpContext http) {
		var ctx = new Dictionary<string, object>();

		// user claims
		var userDict = http.User.Claims
			.GroupBy(c => c.Type)
			.ToDictionary(g => g.Key, g => (object)g.First().Value);

		ctx["user"] = userDict;

		// route values
		var routeDict = http.Request.RouteValues
			.ToDictionary(k => k.Key, v => (object)v.Value?.ToString()!);

		ctx["route"] = routeDict;

		// query string
		var queryDict = http.Request.Query
			.ToDictionary(k => k.Key, v => (object)v.Value.ToString());

		ctx["query"] = queryDict;

		return ctx;
	}
}