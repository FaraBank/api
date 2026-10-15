using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.BankEnterprise.Version1.Protected;
using No1.FaraBank.Api.Security;
using System.Net;
using test.Core;

namespace test.Tests.Protecteds.BankEnterprise;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class GetPagedByFilterEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = BankEnterpriseProtectedController.ControllerUrl;

	private const Permissions Permission = Permissions.ProtectedBankEnterpriseRead;

	public async Task InitializeAsync() {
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
		BankEnterpriseEntity entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		BankEnterpriseEntity entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, "BanX");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		BankEnterpriseProtectedFilter filter = new() { ID = new ComparableFilter<long>(entity1.ID), };
		string queryString = QueryStringSerializer.Serialize(filter);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		PagedOutput<BankEnterpriseProtectedPortable> result = Deserialize<PagedOutput<BankEnterpriseProtectedPortable>>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
		Assert.NotEqual(entity2.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByGlobalIdThenOnlyReturnMatchedItems() {
		// Assert
		BankEnterpriseEntity entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		BankEnterpriseEntity entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, "BanX");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		BankEnterpriseProtectedFilter filter = new() { GlobalID = new ComparableFilter<Guid>(entity1.GlobalID), };
		string queryString = QueryStringSerializer.Serialize(filter);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		PagedOutput<BankEnterpriseProtectedPortable> result = Deserialize<PagedOutput<BankEnterpriseProtectedPortable>>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
		Assert.NotEqual(entity2.GlobalID, result.Items.ToArray()[0].GlobalID);
	}
}