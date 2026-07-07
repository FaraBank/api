using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Portables;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using test.Core;
using static No1.Commons.Exceptions.NullExpressionException;
using static No1.Commons.Utility.ExceptionUtility;
using static test.Core.TestUtility;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "_")]
public class FileProtectedControllerUploadEndpointTests(IntegrationTestFactory factory) : IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files";

	private const string Permission = "Protected.File.Upload";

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
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), Guid.NewGuid().ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), "BankEnterpriseEntity.Logo");
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Contents", "file.txt", "text/plain");
		});

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), Guid.NewGuid().ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), "BankEnterpriseEntity.Logo");
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Contents", "file.txt", "text/plain");
		});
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
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), Guid.NewGuid().ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), "BankEnterpriseEntity.Logo");
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Contents", "file.txt", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("EntityNotFoundGenericException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenRequestedWithNonExistedPatternThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), Guid.NewGuid().ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), "BankEnterpriseEntity.Logo");
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Contents", "file.txt", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("EntityNotFoundGenericException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("Entity of type FilePatternEntity with property Key `BankEnterpriseEntity.Logo` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentEntityGlobalIdThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Contents", "file.txt", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("EntityNotFoundPlainException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity of type BankEnterpriseEntity with GlobalID `{entityGlobalId}` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileIsEmptyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), string.Empty, "file.txt", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity of type BankEnterpriseEntity with GlobalID `{entityGlobalId}` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsNotSuppotedThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var filePattern = await EnsureFilePattern();
		var bankEnterprice = await EnsureBankEnterprise();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), bankEnterprice.GlobalID.ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file.txt", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity of type BankEnterpriseEntity with GlobalID `{bankEnterprice.GlobalID}` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsEmptyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var filePattern = await EnsureFilePattern();
		var bankEnterprice = await EnsureBankEnterprise();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), bankEnterprice.GlobalID.ToString());
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity of type BankEnterpriseEntity with GlobalID `{bankEnterprice.GlobalID}` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenOwnerEntityDoesNotExistsThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("ParameterException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity of type BankEnterpriseEntity with GlobalID `{entityGlobalId}` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenEverythingAreOkThenReturnSuccess() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);
		_ = await client.SendAsync(request);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtected>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtected>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Single(result.Versions);
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await session.Query<FileVersionEntity>().Where(x => result.Versions.Select(xx => xx.ID).ToArray().Contains(x.ID)).CountAsync());

		// verify file is uploaded to seaweed!
	}

	[Fact]
	public async Task WhenNewFileUploadedThenCreateNewVersionAndReturnOk() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtected>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtected>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal(2, result.Versions.Count());
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await session.Query<FileVersionEntity>().Where(x => result.Versions.Select(xx => xx.ID).ToArray().Contains(x.ID)).CountAsync());

		// verify file is uploaded to seaweed!
	}

	[Fact]
	public async Task WhenEntityHasFileThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtected>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtected>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal(2, result.Versions.Count());
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await session.Query<FileVersionEntity>().Where(x => result.Versions.Select(xx => xx.ID).ToArray().Contains(x.ID)).CountAsync());
	}

	[Fact]
	public async Task WhenEntityHasFileThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var entityGlobalId = Guid.NewGuid().ToString();
		var filePattern = await EnsureFilePattern();
		request.Content = new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), entityGlobalId);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), filePattern.Key);
			InsertFile(it, nameof(FileUploadProtectedParam.File), "Hi", "file", "text/plain");
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtected>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtected>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal(2, result.Versions.Count());
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await session.Query<FileVersionEntity>().Where(x => result.Versions.Select(xx => xx.ID).ToArray().Contains(x.ID)).CountAsync());
	}

	private static void InsertContent(MultipartFormDataContent multipart, string name, string content) {
		multipart.Add(new StringContent(content), name);
	}

	private static void InsertFile(MultipartFormDataContent multipart, string name, string content, string fileName, string mimeType) {
		var bytes = Encoding.UTF8.GetBytes(content);
		multipart.Add(
			new ByteArrayContent(bytes).Init(it => it.Headers.ContentType = new MediaTypeHeaderValue(mimeType)),
			name,
			fileName
		);
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Needed")]
	private static MultipartFormDataContent GenerateContent(string? globalId, string entityGlobalIdValue, string fileContentsValue, string fileNameValue, string fileMimeTypeValue) {
		var multipart = new MultipartFormDataContent {
			{ new StringContent(entityGlobalIdValue), "EntityGlobalID" },
			{ new StringContent(entityGlobalIdValue), "EntityGlobalID" },
		};
		if (globalId.IsUsable()) {
			multipart.Add(new StringContent(globalId), "GlobalId");
		}

		var bytes = Encoding.UTF8.GetBytes(fileContentsValue);
		var fileContent = new ByteArrayContent(bytes);
		fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(fileMimeTypeValue);
		multipart.Add(fileContent, "file", fileNameValue);

		return multipart;
	}

	private static async Task ClearAuthorizationCacheAsync(HttpClient client) {
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/Test/X/{nameof(XController.ClearAuthorizationCache)}");
		await client.SendAsync(request).ConfigureAwait(true);
	}

	private async Task<FilePatternEntity> EnsureFilePattern() {
		if ((await this.session.Query<FilePatternEntity>().Where(x => x.Key == "BankEnterpriseEntity.Logo").SingleOrDefaultAsync()) is FilePatternEntity filePattern) {
			return filePattern;
		}

		var fp = new FilePatternEntity() { AuthorizationExpression = string.Empty, EntityType = typeof(BankEnterpriseEntity), Extensions = "jpg", Key = "BankEnterpriseEntity.Logo", PropertName = "Logo", StorageLocation = UploadedFileDownloadMode.DirectLink };
		await this.session.SaveOrUpdateAsync(fp);
		return fp;
	}

	private async Task<BankEnterpriseEntity> EnsureBankEnterprise() {
		if ((await this.session.Query<BankEnterpriseEntity>().SingleOrDefaultAsync()) is BankEnterpriseEntity entity) {
			return entity;
		}

		var e = new BankEnterpriseEntity();
		await this.session.SaveOrUpdateAsync(e);
		return e;
	}

	private async Task EnsureManagerRoleHasNotPermission(HttpClient client) {
		var entity = await this.session.Query<AuthorizationRolePermissionEntity>().Where(x => x.Role == "Manager" && x.Permission == Permission).FirstOrDefaultAsync();
		if (entity == null) {
			return;
		}

		await this.session.DeleteAsync(entity);
		await this.session.FlushAsync();
		await ClearAuthorizationCacheAsync(client);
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