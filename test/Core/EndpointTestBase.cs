using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.Commons.Extensions;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Text.Json;

namespace test.Core;

public abstract class EndpointTestBase(IntegrationTestFactory factory)
{
	protected NHibernate.ISession Session { get; } = factory.Services.GetRequiredService<NHibernate.ISession>();

	protected JsonSerializerOptions JsonOptions { get; } = factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;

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
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/Test/X/{nameof(XController.ClearAuthorizationCache)}");
		await client.SendAsync(request);
	}

	protected async Task EnsureRoleHasNotPermission(HttpClient client, string role, Permissions permission) {
		var deletables = await this.Session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync();
		if (deletables.HasValue()) {
			await this.Session.DeleteAsync(deletables);
			await this.Session.FlushAsync();
		}

		await ClearAuthorizationCacheAsync(client);
	}

	protected async Task EnsureRoleHasPermission(HttpClient client, string role, Permissions permission) {
		_ = (await this.Session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == role && x.Permission == permission).FirstOrDefaultAsync())
			?? await this.Session.SaveAsync(new AuthorizationRolePermissionEntity() { Role = role, Permission = permission });

		await this.Session.FlushAsync();
		await ClearAuthorizationCacheAsync(client);
	}

	protected T Deserialize<T>(HttpResponseMessage response, string body) where T : notnull {
		return TryCatch(() => Exec(() => JsonSerializer.Deserialize<T>(body, this.JsonOptions)), x => throw new DeserializeException<T>(response.StatusCode, body, x));
	}
}