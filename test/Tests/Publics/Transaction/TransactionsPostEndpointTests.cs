using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Linq;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.Transaction;
using No1.FaraBank.Api.Modules.TransactionReference;
using No1.FaraBank.Api.Security;
using System.Net;
using test.Core;
using test.Tests.Publics.BankAccount;

namespace test.Tests.Publics.Transaction;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class TransactionsPostEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Transactions";

	private const Permissions Permission = Permissions.PublicTransactionCreate;

	private const string Iban = "IR123456789012345678901234";

	public async Task InitializeAsync() {
		await ResetAsync(Session);
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(Guid.NewGuid()));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(Guid.NewGuid()));
		await EnsureRoleHasNotPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenOriginalCurrencyIsTooLongThenReturnBadRequest() {
		// Arrange
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(Guid.NewGuid(), originalCurrency: "USDT"));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		VerifyTextsAreEqual("The field OriginalCurrency must be a string with a maximum length of 3.", ParameterErrorMessage(result, "OriginalCurrency"));
	}

	[Fact]
	public async Task WhenReferenceLabelIsTooLongThenReturnBadRequest() {
		// Arrange
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		TransactionReferenceCreatePublicInput reference = new(null, new string('a', FieldLengths.TransactionReferenceLabel + 1), "123");
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(Guid.NewGuid(), references: reference));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		VerifyTextsAreEqual("The field Label must be a string with a maximum length of 256.", ParameterErrorMessage(result, "References[0].Label"));
	}

	[Fact]
	public async Task WhenBankAccountDoesNotExistThenReturnBadRequest() {
		// Arrange
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(Guid.NewGuid()));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		Assert.Equal(typeof(StaticEntityNotFoundException<BankAccountEntity>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		Assert.Equal(0, await Session.Query<TransactionEntity>().CountAsync());
	}

	[Fact]
	public async Task WhenBankAccountBelongsToAnotherUserThenRejectAndPersistNothing() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, Guid.NewGuid(), Iban);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden, HttpStatusCode.BadRequest);
		Assert.Equal(0, await Session.Query<TransactionEntity>().CountAsync());
	}

	[Fact]
	public async Task WhenInputIsValidThenPersistAndReturnTransaction() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		TransactionReferenceCreatePublicInput[] references = [new(Guid.NewGuid(), "Tracking", "123456"), new(Guid.NewGuid(), "Invoice", "INV-1")];
		TransactionCreatePublicInput input = TransactionTestUtility.Input(account.GlobalID, Guid.NewGuid(), references: references);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(input);
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		TransactionPublicPortable result = Deserialize<TransactionPublicPortable>(response.StatusCode, body);
		Assert.Equal(input.GlobalId, result.GlobalId);
		Assert.Equal(input.Amount, result.Amount);
		Assert.Equal(account.GlobalID, result.BankAccountGlobalId);
		Assert.Equal(input.OriginalAmount, result.OriginalAmount);
		Assert.Equal(input.OriginalCurrency, result.OriginalCurrency);
		Assert.Equal(input.Initiated, result.Initiated);
		Assert.Equal(input.Finished, result.Finished);
		Assert.Equal(input.Source, result.Source);
		Assert.Equal(references.OrderBy(x => x.Label).Select(x => (x.GlobalId, x.Label, x.Reference)), result.References.OrderBy(x => x.Label).Select(x => ((Guid?)x.GlobalId, x.Label, x.Reference)));

		TransactionEntity persisted = await Session.Query<TransactionEntity>().Where(x => x.GlobalID == result.GlobalId).SingleAsync();
		Assert.Equal(BankAccountTestUtility.OwnerGlobalId, persisted.OwnerGlobalID);
		Assert.Equal(account.ID, persisted.BankAccount?.ID);
		Assert.Equal(input.Amount, persisted.AmountSigned);
		Assert.Equal(Math.Abs(input.Amount), persisted.AmountAbs);
		Assert.Equal("USD", persisted.OriginalCurrency.Key);
		Assert.Equal(input.Initiated, persisted.Initiated);
		Assert.Equal(input.Finished, persisted.Finished);
		Assert.Equal(input.Source, persisted.Source);
		Assert.Equal(2, await Session.Query<TransactionReferenceEntity>().Where(x => x.Transaction.GlobalID == result.GlobalId).CountAsync());
	}

	[Fact]
	public async Task WhenGlobalIdIsNotProvidedThenGenerateOne() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		TransactionPublicPortable result = Deserialize<TransactionPublicPortable>(response.StatusCode, body);
		Assert.NotEqual(Guid.Empty, result.GlobalId);
		Assert.Equal(1, await Session.Query<TransactionEntity>().Where(x => x.GlobalID == result.GlobalId).CountAsync());
	}

	[Fact]
	public async Task WhenOriginalCurrencyDoesNotExistThenReturnBadRequest() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, originalCurrency: "XXX"));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		Assert.Equal(typeof(StaticEntityNotFoundException<CurrencyEntity>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		Assert.Equal(0, await Session.Query<TransactionEntity>().CountAsync());
	}

	[Fact]
	public async Task WhenOriginalAmountIsProvidedWithoutCurrencyThenReturnBadRequest() {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, originalCurrency: null));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		Assert.Equal(typeof(ParameterException<TransactionCreatePublicInput>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		Assert.Equal(0, await Session.Query<TransactionEntity>().CountAsync());
	}

	[Fact]
	public async Task WhenGlobalIdAlreadyExistsThenReturnBadRequest() {
		// Arrange
		Guid globalId = Guid.NewGuid();
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		HttpClient client = CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, globalId));
		await EnsureRoleHasPermission(client, "Customer", Permission);
		using HttpRequestMessage firstRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(firstRequest);
		firstRequest.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, globalId));
		HttpResponseMessage firstResponse = await client.SendAsync(firstRequest);
		VerifyResponseStatusWithin(firstResponse, await firstResponse.Content.ReadAsStringAsync(), HttpStatusCode.OK);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		Assert.Equal(typeof(ParameterException<TransactionCreatePublicInput>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		Assert.Equal(1, await Session.Query<TransactionEntity>().CountAsync());
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task WhenReferenceGlobalIdIsNotNewThenReturnBadRequest(bool sameRequest) {
		// Arrange
		BankAccountEntity account = await BankAccountTestUtility.EnsureAccountAsync(Session, BankAccountTestUtility.OwnerGlobalId, Iban);
		HttpClient client = CreateClient();
		await EnsureRoleHasPermission(client, "Customer", Permission);
		TransactionReferenceCreatePublicInput reference = new(Guid.NewGuid(), "Tracking", "123456");
		if (!sameRequest) {
			using HttpRequestMessage firstRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
			await AuthenticateAsync(firstRequest);
			firstRequest.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, references: reference));
			HttpResponseMessage firstResponse = await client.SendAsync(firstRequest);
			VerifyResponseStatusWithin(firstResponse, await firstResponse.Content.ReadAsStringAsync(), HttpStatusCode.OK);
		}

		TransactionReferenceCreatePublicInput[] references = sameRequest ? [reference, reference] : [reference];
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		await AuthenticateAsync(request);
		request.Content = TransactionTestUtility.Form(TransactionTestUtility.Input(account.GlobalID, references: references));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		ProblemDetails result = Deserialize<ProblemDetails>(response.StatusCode, body);
		Assert.Equal(typeof(ParameterException<TransactionCreatePublicInput>).FriendlyName(), result.Extensions["exceptionType"]?.ToString());
		Assert.Equal(sameRequest ? 0 : 1, await Session.Query<TransactionEntity>().CountAsync());
	}

	private HttpClient CreateClient() {
		return factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
	}

	private async Task AuthenticateAsync(HttpRequestMessage request) {
		string token = await KeyCloakUtility.Token(factory, CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
	}
}