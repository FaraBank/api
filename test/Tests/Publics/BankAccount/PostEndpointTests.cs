using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Net.Http.Json;
using test.Core;
using test.Tests.Protecteds.BankEnterprise;

namespace test.Tests.Publics.BankAccount;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class PostEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts";

	private const Permissions Permission = Permissions.PublicBankAccountWrite;

	private const string Iban = "IR123456789012345678901234";

	public async Task InitializeAsync() {
		await Session.DeleteAsync($"from {nameof(BankAccountEntity)}");
		await Session.FlushAsync();
		await ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Content = JsonContent.Create(BankAccountTestUtility.Input(Guid.NewGuid(), Iban));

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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(BankAccountTestUtility.Input(Guid.NewGuid(), Iban));
		await EnsureRoleHasNotPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenIbanIsInvalidThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(BankAccountTestUtility.Input(Guid.NewGuid(), "NOT-AN-IBAN"));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.Contains("IBAN", body, StringComparison.Ordinal);
	}

	[Fact]
	public async Task WhenBankEnterpriseDoesNotExistThenReturnBadRequest() {
		// Arrange
		Guid bankEnterpriseGlobalId = Guid.NewGuid();
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(BankAccountTestUtility.Input(bankEnterpriseGlobalId, Iban));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.Equal($"StaticEntityNotFoundException<{nameof(BankEnterpriseEntity)}>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"{nameof(BankEnterpriseEntity)} with GlobalID: {bankEnterpriseGlobalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenAccountGlobalIdDoesNotExistThenReturnBadRequest() {
		// Arrange
		BankEnterpriseEntity bank = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		Guid accountGlobalId = Guid.NewGuid();
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(BankAccountTestUtility.Input(bank.GlobalID, Iban, accountGlobalId));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.Equal(typeof(StaticEntityNotFoundException<BankAccountEntity>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"BankAccountEntity with GlobalID: {accountGlobalId} belongging to {BankAccountTestUtility.OwnerGlobalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString() ?? string.Empty);
	}

	[Fact]
	public async Task WhenCreatingAccountThenReturnAccount() {
		// Arrange
		BankEnterpriseEntity bank = await BankEnterpriseTestUtility.EnsureBankEnterpriseAsync(Session);
		BankAccountPublicInput input = BankAccountTestUtility.Input(bank.GlobalID, Iban);
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(input);
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		BankAccountPublicPortable result = Deserialize<BankAccountPublicPortable>(response.StatusCode, body);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal(input.IBAN, result.IBAN);
		Assert.Equal(input.Currency, result.Currency);
		Assert.Equal(input.Name, result.Name);
		Assert.Equal(input.Number, result.Number);
		Assert.Equal(input.CustomerID, result.CustomerID);
	}
}