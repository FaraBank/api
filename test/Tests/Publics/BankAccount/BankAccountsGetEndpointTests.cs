using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Security;
using System.Net;
using test.Core;

namespace test.Tests.Publics.BankAccount;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class BankAccountsGetEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts";

	private const Permissions Permission = Permissions.PublicBankAccountRead;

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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{EndpointUrl}/1").WithTestName();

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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{EndpointUrl}/{Guid.Empty}").WithTestName();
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
	public async Task WhenCustomerDoesNotOwnAccountThenReturnForbidden() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, Guid.NewGuid(), "IR123456789012345678901234");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{EndpointUrl}/{account.GlobalID}").WithTestName();
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
		Assert.Empty(body);
	}

	[Fact]
	public async Task WhenCustomerOwnsAccountThenReturnAccount() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, "IR123456789012345678901235");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{EndpointUrl}/{account.GlobalID}").WithTestName();
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		var result = Deserialize<BankAccountPublicPortable>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal("IR123456789012345678901235", result.IBAN);
	}

	[Fact]
	public async Task WhenManagerRequestsAccountThenReturnAccount() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, "IR123456789012345678901236");
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{EndpointUrl}/{account.GlobalID}").WithTestName();
		string token = await KeyCloakUtility.Token(factory, AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		var result = Deserialize<BankAccountPublicPortable>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal("IR123456789012345678901236", result.IBAN);
	}
}