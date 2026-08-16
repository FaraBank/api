using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.File;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class FileProtectedControllerTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files";
	private const Permissions Permission = Permissions.ProtectedFileRead;

	public async Task InitializeAsync() {
		this.Session.Clear();
		await TestUtility.ResetAsync(Session);
	}

	public Task DisposeAsync() => Task.CompletedTask;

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
		var entity = await FileTestUtility.EnsureFileAsync(Session);
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + entity.GlobalID).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtectedPortable>(body, this.JsonOptions)), x => throw new DeserializeException<FileProtectedPortable>(response.StatusCode, body, x));

		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal(result.GlobalID, entity.GlobalID);
	}
}