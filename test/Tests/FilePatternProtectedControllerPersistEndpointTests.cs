using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.Commons.Exceptions;
using No1.Commons.Utility;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Portables;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class FilePatternProtectedControllerPersistEndpointTests(IntegrationTestFactory factory) : IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns";

	private const string Permission = "Protected.FilePattern.Write";

	private readonly JsonSerializerOptions jsonOptions = factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;

	private readonly NHibernate.ISession session = factory.Services.GetRequiredService<NHibernate.ISession>();

	public async Task InitializeAsync() {
		this.session.Clear();
		await this.session.DeleteAsync($"from {nameof(FilePatternEntity)}");
		await this.session.FlushAsync();
	}

	public Task DisposeAsync() {
		return Task.CompletedTask;
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasNotPermission(client);

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = ExceptionUtility.TryCatch(() => NullExpressionException.Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithInvalidEntityTypeThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "NotEntityType", "PropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternProtectedParam", "PropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "NonExistedPropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "AuthorizationExpression", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		var current = new FilePatternEntity() { EntityType = typeof(BankEnterpriseEntity), PropertyName = nameof(BankEnterpriseEntity.Logo), Key = "BankEnterpriseEntity.Logo", DownloadMode = UploadedFileDownloadMode.Endpoint };
		await this.session.SaveAsync(current);
		await this.session.FlushAsync();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
		request.Content = JsonContent.Create(new FilePatternProtectedParam(globalId, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("StaticEntityNotFoundException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"FilePatternEntity with GlobalID: {globalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString());
	}

	private static async Task ClearAuthorizationCacheAsync(HttpClient client) {
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/Test/X/{nameof(XController.ClearAuthorizationCache)}");
		await client.SendAsync(request).ConfigureAwait(true);
	}

	private async Task EnsureManagerRoleHasNotPermission(HttpClient client) {
		await this.session.DeleteAsync(await this.session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == "Manager" && x.Permission == Permission).FirstOrDefaultAsync().ConfigureAwait(true)).ConfigureAwait(true);
		await this.session.FlushAsync().ConfigureAwait(true);
		await ClearAuthorizationCacheAsync(client).ConfigureAwait(true);
	}

	private async Task EnsureManagerRoleHasPermission(HttpClient client) {
		_ = (await this.session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == "Manager" && x.Permission == Permission).FirstOrDefaultAsync().ConfigureAwait(true))
			?? await this.session.SaveAsync(new AuthorizationRolePermissionEntity() { Role = "Manager", Permission = Permission }).ConfigureAwait(true);

		await this.session.FlushAsync().ConfigureAwait(true);
		await ClearAuthorizationCacheAsync(client).ConfigureAwait(true);
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "_")]
	private async Task Execute(string sql) {
		var dbCommand = this.session.Connection.CreateCommand();
		dbCommand.CommandText = sql;
		await dbCommand.ExecuteNonQueryAsync().ConfigureAwait(true);
	}
}