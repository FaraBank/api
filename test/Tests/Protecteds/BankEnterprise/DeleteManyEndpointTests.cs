using Microsoft.AspNetCore.Hosting;
using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.BankEnterprise.Version1.Protected;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Security;
using System.Globalization;
using System.Net;
using test.Core;
using test.Tests.Protecteds.File;

namespace test.Tests.Protecteds.BankEnterprise;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class DeleteManyEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = BankEnterpriseProtectedController.ControllerUrl;

	private const Permissions Permission = Permissions.ProtectedBankEnterpriseWrite;

	public async Task InitializeAsync() {
		await ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "?ids=1").WithTestName();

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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "?ids=1").WithTestName();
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
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "?ids=1").WithTestName();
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
		BankEnterpriseEntity entity2 = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session, "Name2");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + $"?ids={entity1.ID}&ids={entity2.ID}").WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		string[] result = Deserialize<string[]>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.NotNull(result);
		Assert.Equal([entity1.ID.ToString(CultureInfo.InvariantCulture), entity2.ID.ToString(CultureInfo.InvariantCulture),], result);
		Assert.Equal(0, await Session.Query<BankEnterpriseEntity>().CountAsync());
	}

	[Fact(Skip = "Will be enabled after BankAccount added")]
	public async Task WhenDeletingUsedBankEnterpriseThenReturnBadRequest() {
		// Arrange
		FileEntity file = await FileTestUtility.EnsureFileAsync(Session);
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, EndpointUrl + "/" + file.Pattern.ID).WithTestName();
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