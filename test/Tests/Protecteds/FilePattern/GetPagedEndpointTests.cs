using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.FilePattern;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class GetPagedEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const Permissions Permission = Permissions.ProtectedFilePatternRead;

	public async Task InitializeAsync() {
		this.Session.Clear();
		await TestUtility.ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Assert
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Assert
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();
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
		// Assert
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();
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
	public async Task WhenFilterByIdThenOnlyReturnMatchedItems() {
		// Assert
		var entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var filter = new FilePatternProtectedFilter() { ID = new ComparableFilter<long>(entity1.ID) };
		var queryString = QueryStringSerializer.Serialize(filter);
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, this.JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByGlobalIdThenOnlyReturnMatchedItems() {
		// Assert
		var entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var filter = new FilePatternProtectedFilter() { GlobalID = new ComparableFilter<Guid>(entity1.GlobalID) };
		var queryString = QueryStringSerializer.Serialize(filter);
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, this.JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByKeyThenOnlyReturnMatchedItems() {
		// Assert
		var entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var filter = new FilePatternProtectedFilter() { Key = new TextFilter(entity1.Key) };
		var queryString = QueryStringSerializer.Serialize(filter);
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, this.JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}
}