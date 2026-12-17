using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.BankEnterprise.Version1.Public;
using No1.FaraBank.Api.Security;
using System.Net;
using test.Core;
using test.Tests.Protecteds.File;

namespace test.Tests.Publics.BankEnterprise;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class GetEdndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = BankEnterprisePublicController.ControllerUrl;

	private const Permissions Permission = Permissions.PublicBankEnterpriseRead;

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
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasNotPermission(client, "Customer", Permission);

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
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusExcept(response, body, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenEntityFoundThenReturnSuccess() {
		// Assert
		BankEnterpriseEntity entity = await FileTestUtility.EnsureBankEnterprise(Session);
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		IEnumerable<BankEnterprisePublicPortable> result = Deserialize<IEnumerable<BankEnterprisePublicPortable>>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Single(result);
		Assert.Contains(result!, it => it.GlobalID == entity.GlobalID);
	}
}