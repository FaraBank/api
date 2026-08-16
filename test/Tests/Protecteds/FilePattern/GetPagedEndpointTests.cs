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
		Session.Clear();
		await ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Assert
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Assert
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasNotPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Assert
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusExcept(response, body, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenFilterByIdThenOnlyReturnMatchedItems() {
		// Assert
		FilePatternEntity entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		FilePatternProtectedFilter filter = new() { ID = new ComparableFilter<long>(entity1.ID), };
		string queryString = QueryStringSerializer.Serialize(filter);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		PagedOutput<FilePatternProtectedPortable> result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByGlobalIdThenOnlyReturnMatchedItems() {
		// Assert
		FilePatternEntity entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		FilePatternProtectedFilter filter = new() { GlobalID = new ComparableFilter<Guid>(entity1.GlobalID), };
		string queryString = QueryStringSerializer.Serialize(filter);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		PagedOutput<FilePatternProtectedPortable> result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByKeyThenOnlyReturnMatchedItems() {
		// Assert
		FilePatternEntity entity1 = await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo1");
		await FilePatternTestUtility.EnsureFilePatternAsync(Session, propertyName: "Logo2");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		FilePatternProtectedFilter filter = new() { Key = new TextFilter(entity1.Key), };
		string queryString = QueryStringSerializer.Serialize(filter);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		PagedOutput<FilePatternProtectedPortable> result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<PagedOutput<FilePatternProtectedPortable>>(body, JsonOptions)), x => throw new DeserializeException<PagedOutput<FilePatternProtectedPortable>>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
	}
}