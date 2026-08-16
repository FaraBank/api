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
		var entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		var entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, name: "BanX");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var filter = new BankEnterpriseProtectedFilter() { ID = new ComparableFilter<long>(entity1.ID) };
		var queryString = QueryStringSerializer.Serialize(filter);
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = Deserialize<PagedOutput<BankEnterpriseProtectedPortable>>(response, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
		Assert.NotEqual(entity2.GlobalID, result.Items.ToArray()[0].GlobalID);
	}

	[Fact]
	public async Task WhenFilterByGlobalIdThenOnlyReturnMatchedItems() {
		// Assert
		var entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		var entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, name: "BanX");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var filter = new BankEnterpriseProtectedFilter() { GlobalID = new ComparableFilter<Guid>(entity1.GlobalID) };
		var queryString = QueryStringSerializer.Serialize(filter);
		using var request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl + "/?" + queryString).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = Deserialize<PagedOutput<BankEnterpriseProtectedPortable>>(response, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result.Items);
		Assert.Equal(entity1.GlobalID, result.Items.ToArray()[0].GlobalID);
		Assert.NotEqual(entity2.GlobalID, result.Items.ToArray()[0].GlobalID);
	}
}