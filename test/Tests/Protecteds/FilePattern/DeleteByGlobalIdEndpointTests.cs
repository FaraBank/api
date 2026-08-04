using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Models;
using System.Net;
using test.Core;

namespace test.Tests.Protecteds.FilePattern;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class DeleteByGlobalIdEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const string Permission = "Protected.FilePattern.Write";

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
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();

		var response = await client.SendAsync(request);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasNotPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);

		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var response = await client.SendAsync(request);

		Assert.False(response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden);
	}
}