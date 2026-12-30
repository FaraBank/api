using IdentityModel.Client;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Controllers.X;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Text.Json;

namespace test.Core;

public abstract class EndpointTestBase(IntegrationTestFactory factory)
{
	public const string AdminUser = "appadmin@behzadian.com";

	public const string CustomerUser = "appuser@behzadian.com";

	protected Nession Session { get; } = factory.Services.GetRequiredService<Nession>();

	protected JsonSerializerOptions JsonOptions { get; } = factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;

	protected static string[] ParameterErrorMessages(ProblemDetails problemDetails, string parameter) {
		ArgumentNullException.ThrowIfNull(problemDetails);

		if (!problemDetails.Extensions.TryGetValue("errors", out var errors)) {
			throw new InvalidOperationException();
		}

		if (errors is not JsonElement errorsElement) {
			throw new InvalidOperationException();
		}

		return [.. errorsElement.TryGetStringArray(parameter)];
	}

	protected static string ParameterErrorMessage(ProblemDetails problemDetails, string parameter) {
		return ParameterErrorMessages(problemDetails, parameter)[0];
	}

	protected static void VerifyResponseStatusWithin(HttpResponseMessage response, string body, params HttpStatusCode[] statuses) {
		ArgumentNullException.ThrowIfNull(response);
		ArgumentNullException.ThrowIfNull(statuses);
		Assert.True(statuses.Contains(response.StatusCode), $"Status `{response.StatusCode}` is not within expected statuses [{string.Join(", ", statuses)}].\nBody is {(body.IsUsable() ? $"\n{body}" : "[EMPTY]")}");
	}

	protected static void VerifyResponseStatusExcept(HttpResponseMessage response, string body, params HttpStatusCode[] statuses) {
		ArgumentNullException.ThrowIfNull(response);
		ArgumentNullException.ThrowIfNull(statuses);
		Assert.False(statuses.Contains(response.StatusCode), $"Status `{response.StatusCode}` is within unexpected statuses [{string.Join(", ", statuses)}].\nBody is {(body.IsUsable() ? $"\n{body}" : "[EMPTY]")}");
	}

	protected static async Task ClearAuthorizationCacheAsync(HttpClient client) {
		ArgumentNullException.ThrowIfNull(client);
		using HttpRequestMessage request = new(HttpMethod.Post, $"/Test/X/{nameof(XController.ClearAuthorizationCache)}");
		await client.SendAsync(request);
	}

	protected async Task EnsureRoleHasNotPermission(HttpClient client, string role, Permissions permission) {
		AuthorizationRolePermissionEntity? deletables = await Session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync();
		if (deletables.HasValue()) {
			await Session.DeleteAsync(deletables);
			await Session.FlushAsync();
		}

		await ClearAuthorizationCacheAsync(client);
	}

	protected async Task EnsureRoleHasPermission(HttpClient client, string role, Permissions permission) {
		_ = await Session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync() ?? await Session.SaveAsync(new AuthorizationRolePermissionEntity { Role = role, Permission = permission, });

		await Session.FlushAsync();
		await ClearAuthorizationCacheAsync(client);
	}

	protected T Deserialize<T>(HttpStatusCode statusCode, string body) where T : notnull {
		return TryCatch(() => Exec(() => JsonSerializer.Deserialize<T>(body, JsonOptions)), x => throw new DeserializeException<T>(statusCode, body, x));
	}
}