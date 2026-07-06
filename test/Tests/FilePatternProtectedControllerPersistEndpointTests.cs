using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate;
using NHibernate.Linq;
using No1.FaraBank.Api;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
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

	private readonly ISession session = factory.Services.GetRequiredService<ISession>();

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	public async Task InitializeAsync() {
		var s1 = factory.Services.GetRequiredService<ISession>();
		var s2 = factory.Services.GetRequiredService<ISession>();
		Console.WriteLine($"{((NHibernate.Impl.SessionImpl)s1).SessionId}");
		Console.WriteLine($"{((NHibernate.Impl.SessionImpl)s2).SessionId}");

		Console.WriteLine($"PermissionsRolesAsync: session id: {((NHibernate.Impl.SessionImpl)this.session).SessionId}");
		this.session.BeginTransaction();
		await this.Execute("SAVEPOINT start;").ConfigureAwait(true);
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1849:Call async methods when in an async method", Justification = "_")]
	public async Task DisposeAsync() {
		await this.Execute("ROLLBACK TO start;").ConfigureAwait(true);

		await Task.CompletedTask.ConfigureAwait(false);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasNotPermission();

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "EntityType", "ProppertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithInvalidEntityTypeThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "NotEntityType", "PropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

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
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternProtectedParam", "PropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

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
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "PropertyName", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `PropertyName` specified in `PropertyName` is not valid because `Property does not exist in type FilePatternEntity`.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithNonFileEntityPropertyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "FilePatternEntity", "EntityType", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Value `PropertyName` specified in `PropertyName` is not valid because `Proprty has type `Type` instead of `FileEntity``.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenPatternAlreadyExistsThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new FilePatternProtectedParam(null, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

		var current = new FilePatternEntity() { EntityType = typeof(BankEnterpriseEntity), PropertName = nameof(BankEnterpriseEntity.Logo), Key = "BankEnterpriseEntity.Logo", StorageLocation = UploadedFileDownloadMode.Endpoint };
		await this.session.SaveAsync(current);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"Value `PropertyName` specified in `PropertyName` is not valid because `pattern `{current.GlobalID}` already uses key `BankEnterpriseEntity.Logo``.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenProvidedGlobalIdDoesNotExistThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var globalId = Guid.NewGuid();
		request.Content = JsonContent.Create(new FilePatternProtectedParam(globalId, UploadedFileDownloadMode.DirectLink, "BankEnterpriseEntity", "Logo", "Extensions", "AuthorizationExpression"));
		await this.EnsureManagerRoleHasPermission();

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("EntityNotFoundGenericException<FilePatternProtectedParam>", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"Entity of type FilePatternEntity with GlobalID: {globalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString());
	}

	private async Task EnsureManagerRoleHasNotPermission() {
		await this.session.DeleteAsync(await this.session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == "Manager" && x.Permission == Permission).FirstOrDefaultAsync().ConfigureAwait(true)).ConfigureAwait(true);
		await this.session.FlushAsync().ConfigureAwait(true);
		await this.Execute("SAVEPOINT x;").ConfigureAwait(true);
		factory.Services.GetNeededService<IAuthorizationCache>().ClearCache();
	}

	private async Task EnsureManagerRoleHasPermission() {
		_ = (await this.session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == "Manager" && x.Permission == Permission).FirstOrDefaultAsync().ConfigureAwait(true))
		?? await this.session.SaveAsync(new AuthorizationRolePermissionEntity() { Role = "Manager", Permission = Permission }).ConfigureAwait(true);

		await this.session.FlushAsync().ConfigureAwait(true);
		factory.Services.GetNeededService<IAuthorizationCache>().ClearCache();
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "_")]
	private async Task Execute(string sql) {
		var dbCommand = this.session.Connection.CreateCommand();
		dbCommand.CommandText = sql;
		await dbCommand.ExecuteNonQueryAsync().ConfigureAwait(true);
	}
}