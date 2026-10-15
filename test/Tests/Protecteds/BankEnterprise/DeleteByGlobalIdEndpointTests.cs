using Microsoft.AspNetCore.Hosting;
using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.BankEnterprise.Version1.Protected;
using No1.FaraBank.Api.Modules.File;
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
		Session.Clear();
		await ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + Guid.NewGuid()).WithTestName();

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + Guid.NewGuid()).WithTestName();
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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + Guid.NewGuid()).WithTestName();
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
	public async Task WhenDeletingUnusedBankEnterpriseThenDeleteAndReturnSuccess() {
		// Arrange
		BankEnterpriseEntity entity1 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		BankEnterpriseEntity entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, "BanX");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + entity1.GlobalID).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		BankEnterpriseProtectedPortable result = Deserialize<BankEnterpriseProtectedPortable>(response.StatusCode, body);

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
		FileEntity file = await FileTestUtility.EnsureFileAsync(Session);
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + file.Pattern.GlobalID).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
	}
}