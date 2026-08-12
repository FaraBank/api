using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Security;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.FilePattern;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class PersistEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const Permissions Permission = Permissions.ProtectedFilePatternWrite;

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
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));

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
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasNotPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithInvalidEntityTypeThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "NotEntityType", "PropertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `NotEntityType` specified in `EntityType` is not valid because `Type can not be loaded.`.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithNonEntityTypeThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternProtectedParam", "PropertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `FilePatternProtectedParam` specified in `EntityType` is not valid because `Type is not an entity.`.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithNonExistedPropertyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "NonExistedPropertyName", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `NonExistedPropertyName` specified in `PropertyName` is not valid because `Property does not exist in type FilePatternEntity.`.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithNonFileEntityPropertyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "AuthorizationExpression", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `AuthorizationExpression` specified in `PropertyName` is not valid because `Property has type `String` instead of `FileEntity``.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenPatternAlreadyExistsThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		var current = new FilePatternEntity() { EntityType = typeof(BankEnterpriseEntity).Name, PropertyName = nameof(BankEnterpriseEntity.Logo), Key = "BankEnterpriseEntity.Logo", DownloadMode = UploadedFileDownloadMode.Proxy };
		await this.Session.SaveAsync(current);
		await this.Session.FlushAsync();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"Value `BankEnterpriseEntity` specified in `EntityType` is not valid because `pattern `{current.GlobalID}` already uses key `BankEnterpriseEntity.Logo``.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenProvidedGlobalIdDoesNotExistThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var globalId = Guid.NewGuid();
		request.Content = JsonContent.Create(new FilePatternProtectedParam(globalId, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.BadRequest);
		Assert.NotNull(result);
		Assert.Equal("StaticEntityNotFoundException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"FilePatternEntity with GlobalID: {globalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenEverythingIsGoodThenCreateEntityAndReturn() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "jpg", 10 * 1024 * 1024, "AuthorizationExpression"));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<FilePatternProtectedPortable>(body, this.JsonOptions);

		// Assert
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.NotNull(result);
	}
}