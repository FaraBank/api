using Amazon.S3;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.asp.NET.Commons.Utility;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Portables;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using test.Core;
using static No1.Commons.Exceptions.NullExpressionException;
using static No1.Commons.Utility.ExceptionUtility;
using static test.Core.TestUtility;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "_")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Assertions", "xUnit2024:Do not use boolean asserts for simple equality tests", Justification = "_")]
public partial class FileProtectedControllerUploadEndpointTests(IntegrationTestFactory factory) : IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files";

	private const string Permission = "Protected.File.Upload";

	private const string Extensions = "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic|svg";

	private readonly JsonSerializerOptions jsonOptions = factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;

	private readonly NHibernate.ISession session = factory.Services.GetRequiredService<NHibernate.ISession>();

	public async Task InitializeAsync() {
		this.session.Clear();
		if ((await session.Query<FileVersionPropertyEntity>().ToListAsync()) is { Count: > 0 } properties) {
			foreach (var item in properties) {
				await session.DeleteAsync(item);
			}
		}

		await this.session.FlushAsync();

		if ((await session.Query<FileVersionEntity>().ToListAsync()) is { Count: > 0 } versions) {
			foreach (var item in versions) {
				await session.DeleteAsync(item);
			}
		}

		await this.session.FlushAsync();

		if ((await session.Query<FileEntity>().ToListAsync()) is { Count: > 0 } files) {
			foreach (var item in files) {
				await session.DeleteAsync(item);
			}
		}

		await this.session.FlushAsync();

		if ((await session.Query<FilePatternEntity>().ToListAsync()) is { Count: > 0 } patterns) {
			foreach (var item in patterns) {
				await session.DeleteAsync(item);
			}
		}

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
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo"));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo"));
		});
		await this.EnsureManagerRoleHasNotPermission(client);

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo"));
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentPatternThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo"));
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("EntityNotFoundGenericException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("Entity of type FilePatternEntity with property Key `BankEnterpriseEntity.Logo` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentEntityGlobalIdThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, Out(Guid.NewGuid(), out var entityGlobalId), filePattern.Key));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("EntityNotFoundPlainException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Entity BankEnterpriseEntity with id `{entityGlobalId}` not found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileIsEmptyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleEmptyFile, Out(Guid.NewGuid(), out var _), filePattern.Key));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("EmptyFileUploadedException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual(string.Empty, result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsNotSuppotedThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		var bankEnterprice = await EnsureBankEnterprise();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, bankEnterprice.GlobalID, filePattern.Key));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("UnsupportedFileException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Exntions `.txt` is not allowed. Allowed extensions are {Extensions}.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsEmptyThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		var bankEnterprice = await EnsureBankEnterprise();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleExtlessFile, bankEnterprice.GlobalID, filePattern.Key));
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("ExtensionlessFileUploadException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"File has not extension.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenEverythingIsOkThenReturnSuccess() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		var bankEnterprice = await EnsureBankEnterprise();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprice.GlobalID, filePattern.Key));
		});
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtectedPortable>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtectedPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Single(result.Versions);
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(1, await session.Query<FileVersionEntity>().Where(x => x.File.ID == result.ID).CountAsync());

		var s3 = factory.Services.GetNeededService<IAmazonS3>();
		var storageConfig = factory.Services.GetNeededService<StorageConfig>();
		var fileResponse = await s3.GetObjectAsync(storageConfig.BucketName, result.TheFileVersionGlobalID.ToString());
		using var fileReader = new StreamReader(fileResponse.ResponseStream);
		string fileContent = await fileReader.ReadToEndAsync();
		Assert.Equal(20_526, fileContent.Length);
	}

	[Fact]
	public async Task WhenNewFileUploadedThenCreateNewVersionAndReturnOk() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		var bankEnterprise = await EnsureBankEnterprise();
		await this.EnsureManagerRoleHasPermission(client);

		using var arranegRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arranegRequest.Headers.Add("Authorization", $"Bearer {token}");
		arranegRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key));
		var uploaded = await GetResponseAsync<FileProtectedPortable>(client, arranegRequest, jsonOptions);

		using var actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(uploaded.GlobalID, TestFile.SampleSVGFile.Value, bankEnterprise.GlobalID, filePattern.Key));

		// Act
		var response = await client.SendAsync(actRequest);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtectedPortable>(body, this.jsonOptions)), x => throw new DeserializeException<FileProtectedPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Equal(2, result.Versions.Count());
		Assert.Equal(1, await session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await session.Query<FileVersionEntity>().Where(x => x.File.ID == result.ID).CountAsync());

		var s3 = factory.Services.GetNeededService<IAmazonS3>();
		var storageConfig = factory.Services.GetNeededService<StorageConfig>();
		var fileResponse = await s3.GetObjectAsync(storageConfig.BucketName, result.TheFileVersionGlobalID.ToString());
		using var fileReader = new StreamReader(fileResponse.ResponseStream);
		string fileContent = await fileReader.ReadToEndAsync();
		Assert.Equal(6_572, fileContent.Length);
	}

	[Fact]
	public async Task WhenEntityAlreadyHasFileThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern();
		var bankEnterprise = await EnsureBankEnterprise();
		await this.EnsureManagerRoleHasPermission(client);

		using var arrangeRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arrangeRequest.Headers.Add("Authorization", $"Bearer {token}");
		arrangeRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key));
		var uploaded = await GetResponseAsync<FileProtectedPortable>(client, arrangeRequest, jsonOptions);

		using var actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key));

		// Act
		var response = await client.SendAsync(actRequest);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("FileAlreadyUploadedException", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"Currently there is a file for pattern {filePattern.Key} for entity {bankEnterprise.GlobalID} with file id {uploaded.GlobalID}", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenEntityIsOwnableThenReturnForbidden() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		var filePattern = await EnsureFilePattern(entityType: typeof(TransactionEntity), propertyName: nameof(TransactionEntity.Picture));
		var transaction = await EnsureTransaction(Guid.NewGuid());
		await this.EnsureManagerRoleHasPermission(client);

		using var actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));

		// Act
		var response = await client.SendAsync(actRequest);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden, body);
		Assert.Equal("UnownableEntityNeededException", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Entity TransactionEntity is ownable. Entity must be not ownable.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenFileIsBigThenReturnBadRequest() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		var token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var filePattern = await EnsureFilePattern(maxSize: 100);
		var bankEnterprise = await EnsureBankEnterprise();
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key));
		await this.EnsureManagerRoleHasPermission(client);

		// Act
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("BigFileUploadedException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("File size (38,043 bytes) is bigger than allowed (100 bytes)", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	private static MultipartFormDataContent Generate(FileUploadProtectedParam param) {
		return new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadProtectedParam.GlobalID), param.GlobalID.ToString() ?? string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.EntityGlobalID), param.EntityGlobalID.ToString() ?? string.Empty);
			InsertContent(it, nameof(FileUploadProtectedParam.PatternKey), param.PatternKey);
			if (param.File is TestFile testFile) {
				InsertFile(it, nameof(FileUploadProtectedParam.File), testFile.Content, testFile.FileName, testFile.MimeType);
			}
		});
	}

	private static async Task<T> GetResponseAsync<T>(HttpClient client, HttpRequestMessage request, JsonSerializerOptions jsonOptions)
	where T : notnull {
		var response = await client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		return TryCatch(() => Exec(() => JsonSerializer.Deserialize<T>(body, jsonOptions)), x => throw new DeserializeException<T>(response.StatusCode, body, x));
	}

	private static void InsertContent(MultipartFormDataContent multipart, string name, string content) {
		multipart.Add(new StringContent(content), name);
	}

	private static void InsertFile(MultipartFormDataContent multipart, string name, byte[] content, string fileName, string mimeType) {
		multipart.Add(
			new ByteArrayContent(content).Init(it => it.Headers.ContentType = new MediaTypeHeaderValue(mimeType)),
			name,
			fileName
		);
	}

	private static async Task ClearAuthorizationCacheAsync(HttpClient client) {
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/Test/X/{nameof(XController.ClearAuthorizationCache)}");
		await client.SendAsync(request).ConfigureAwait(true);
	}

	private async Task<FilePatternEntity> EnsureFilePattern(Type? entityType = null, string? propertyName = null, long maxSize = 100 * 1024) {
		entityType ??= typeof(BankEnterpriseEntity);
		propertyName ??= nameof(BankEnterpriseEntity.Logo);
		string key = $"{entityType.Name}.{propertyName}";

		if ((await this.session.Query<FilePatternEntity>().Where(x => x.Key == key).SingleOrDefaultAsync()) is FilePatternEntity filePattern) {
			if (filePattern.MaxLength != maxSize) {
				filePattern.MaxLength = maxSize;
				await session.UpdateAsync(filePattern);
			}

			return filePattern;
		}

		await this.session.SaveOrUpdateAsync(Out(new FilePatternEntity() { MaxLength = maxSize, AuthorizationExpression = string.Empty, EntityType = entityType, Extensions = Extensions, Key = key, PropertName = propertyName, DownloadMode = UploadedFileDownloadMode.DirectLink }, out var fp));
		return fp;
	}

	private async Task<TransactionEntity> EnsureTransaction(Guid ownerGlobalId) {
		if ((await this.session.Query<TransactionEntity>().Where(x => x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync()) is TransactionEntity entity) {
			return entity;
		}

		await this.session.SaveOrUpdateAsync(Out(out var e, new TransactionEntity() { OwnerGlobalID = ownerGlobalId }));
		return e;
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
}