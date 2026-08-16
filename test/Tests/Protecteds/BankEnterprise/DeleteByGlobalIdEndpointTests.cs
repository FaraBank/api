using Microsoft.AspNetCore.Hosting;
using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.BankEnterprise.Version1.Protected;
using No1.FaraBank.Api.Security;
using System.Net;
using test.Core;
using test.Tests.Protecteds.File;

namespace test.Tests.Protecteds.BankEnterprise;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class DeleteByGlobalIdEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = BankEnterpriseProtectedController.ControllerUrl;

	private const Permissions Permission = Permissions.ProtectedBankEnterpriseWrite;

	public async Task InitializeAsync() {
		this.Session.Clear();
		await TestUtility.ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + Guid.NewGuid()).WithTestName();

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
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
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
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + System.Guid.NewGuid()).WithTestName();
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
	public async Task WhenDeletingUnusedBankEnterpriseThenDeleteAndReturnSuccess() {
		// Arrange
		var entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		var entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, name: "BanX");
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + entity1.GlobalID).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = Deserialize<BankEnterpriseProtectedPortable>(response, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.NotNull(result);
		Assert.Equal(entity1.GlobalID, result.GlobalID);
		Assert.Equal(0, await Session.Query<BankEnterpriseEntity>().Where(x => x.Name == entity1.Name).CountAsync());
		Assert.Equal(1, await Session.Query<BankEnterpriseEntity>().Where(x => x.Name == entity2.Name).CountAsync());
	}

	[Fact(Skip = "Will be enabled after BankAccount added")]
	public async Task WhenDeletingUsedBankEnterpriseThenReturnBadRequest() {
		// Arrange
		var file = await FileTestUtility.EnsureFileAsync(Session);
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + file.Pattern.GlobalID).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
	}
}