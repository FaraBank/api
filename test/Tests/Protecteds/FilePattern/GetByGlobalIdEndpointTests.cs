using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.FilePattern;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class GetByGlobalIdEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const string Permission = "Protected.FilePattern.Read";

	public async Task InitializeAsync() {
		this.Session.Clear();
		await this.Session.DeleteAsync($"from {nameof(FilePatternEntity)}");
		await this.Session.FlushAsync();
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasNotPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		VerifyResponseStatusExcept(response, body, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenEntityNotFoundThenReturnNotFound() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		VerifyResponseStatusWithin(response, body, HttpStatusCode.NoContent);
	}

	[Fact]
	public async Task WhenEntityFoundThenReturnSuccess() {
		var entity = await FilePatternTestUtility.EnsureFilePatternAsync(Session);
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + entity.GlobalID).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FilePatternProtectedPortable>(body, this.JsonOptions)), x => throw new DeserializeException<FilePatternProtectedPortable>(response.StatusCode, body, x));

		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal(result.GlobalID, entity.GlobalID);
	}
}