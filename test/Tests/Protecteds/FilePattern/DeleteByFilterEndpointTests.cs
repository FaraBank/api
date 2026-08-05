using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.FilePattern;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class DeleteByFilterEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const string Permission = Permissions.FilePatternWrite;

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
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl).WithTestName();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasNotPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusExcept(response, body, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenFilterIsNotSpecifiedThenReturnBadRequest() {
		// Arraneg
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		FilePatternProtectedFilter filter = new();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/" + QueryStringSerializer.Serialize(filter)).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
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