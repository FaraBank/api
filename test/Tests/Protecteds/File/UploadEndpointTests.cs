using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Linq;
using No1.asp.NET.Commons.Utility;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Modules.Transaction;
using No1.FaraBank.Api.Security;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using test.Core;

namespace test.Tests.Protecteds.File;

[Collection(nameof(IntegrationTestCollectionDefinition))]
[SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "_")]
[SuppressMessage("Assertions", "xUnit2024:Do not use boolean asserts for simple equality tests", Justification = "_")]
public class UploadEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files";

	private const Permissions Permission = Permissions.ProtectedFileUpload;

	private const string Extensions = "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic|svg";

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
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo", null));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo", null));
		});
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
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo", null));
		});
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentPatternThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, Guid.NewGuid(), "BankEnterpriseEntity.Logo", null));
		});
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("StaticEntityNotFoundException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("FilePatternEntity with property Key `BankEnterpriseEntity.Logo` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentEntityGlobalIdThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, Out(Guid.NewGuid(), out Guid entityGlobalId), filePattern.Key, null));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("DynamicEntityNotFoundException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"BankEnterpriseEntity with GlobalID: {entityGlobalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileIsEmptyThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleEmptyFile, Out(Guid.NewGuid(), out _), filePattern.Key, null));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("EmptyFileUploadedException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual(string.Empty, result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsNotSuppotedThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		BankEnterpriseEntity bankEnterprice = await EnsureBankEnterprise();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleTextFile, bankEnterprice.GlobalID, filePattern.Key, null));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("UnsupportedFileException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"Extension `.txt` is not allowed. Allowed extensions are {Extensions}.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsEmptyThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		BankEnterpriseEntity bankEnterprice = await EnsureBankEnterprise();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SampleExtlessFile, bankEnterprice.GlobalID, filePattern.Key, null));
		});
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("ExtensionlessFileUploadException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("File has not extension.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenEverythingIsOkThenReturnSuccess() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		BankEnterpriseEntity bankEnterprice = await EnsureBankEnterprise();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprice.GlobalID, filePattern.Key, null));
		});
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		FileProtectedPortable result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtectedPortable>(body, JsonOptions)), x => throw new DeserializeException<FileProtectedPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Equal(1, await Session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(1, await Session.Query<FileVersionEntity>().Where(x => x.File.ID == result.ID).CountAsync());

		IAmazonS3 s3 = factory.Services.GetNeededService<IAmazonS3>();
		StorageConfig storageConfig = factory.Services.GetNeededService<StorageConfig>();
		GetObjectResponse? fileResponse = await s3.GetObjectAsync(storageConfig.BucketName(filePattern.DownloadMode), result.VersionGlobalID.ToString());
		using StreamReader fileReader = new(fileResponse.ResponseStream);
		string fileContent = await fileReader.ReadToEndAsync();
		Assert.Equal(20_526, fileContent.Length);
	}

	[Fact]
	public async Task WhenNewFileUploadedThenCreateNewVersionAndReturnOk() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		BankEnterpriseEntity bankEnterprise = await EnsureBankEnterprise();
		await EnsureRoleHasPermission(client, "Manager", Permission);

		using HttpRequestMessage arranegRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arranegRequest.Headers.Add("Authorization", $"Bearer {token}");
		arranegRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key, null));
		FileProtectedPortable uploaded = await GetResponseAsync<FileProtectedPortable>(client, arranegRequest, JsonOptions);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(uploaded.GlobalID, TestFile.SampleSVGFile.Value, bankEnterprise.GlobalID, filePattern.Key, null));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		FileProtectedPortable result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FileProtectedPortable>(body, JsonOptions)), x => throw new DeserializeException<FileProtectedPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Equal(1, await Session.Query<FileEntity>().Where(x => x.ID == result.ID).CountAsync());
		Assert.Equal(2, await Session.Query<FileVersionEntity>().Where(x => x.File.ID == result.ID).CountAsync());

		IAmazonS3 s3 = factory.Services.GetNeededService<IAmazonS3>();
		StorageConfig storageConfig = factory.Services.GetNeededService<StorageConfig>();
		GetObjectResponse? fileResponse = await s3.GetObjectAsync(storageConfig.BucketName(filePattern.DownloadMode), result.VersionGlobalID.ToString());
		using StreamReader fileReader = new(fileResponse.ResponseStream);
		string fileContent = await fileReader.ReadToEndAsync();
		Assert.Equal(TestFile.SampleSVGFile.Value.Content.Length, fileContent.Length);
	}

	[Fact]
	public async Task WhenEntityAlreadyHasFileUpdateEntity() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		BankEnterpriseEntity bankEnterprise = await EnsureBankEnterprise();
		await EnsureRoleHasPermission(client, "Manager", Permission);

		using HttpRequestMessage arrangeRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arrangeRequest.Headers.Add("Authorization", $"Bearer {token}");
		arrangeRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key, null));
		FileProtectedPortable uploaded = await GetResponseAsync<FileProtectedPortable>(client, arrangeRequest, JsonOptions);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key, null));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		FileProtectedPortable result = Deserialize<FileProtectedPortable>(response.StatusCode, body);

		// Assert
		Assert.NotNull(result);
		VerifyResponseStatusWithin(response, body, HttpStatusCode.OK);
		Assert.Equal(uploaded.GlobalID, result.GlobalID);
	}

	[Fact]
	public async Task WhenEntityIsOwnableThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern(typeof(TransactionEntity), nameof(TransactionEntity.Picture));
		TransactionEntity transaction = await EnsureTransaction(Guid.NewGuid());
		await EnsureRoleHasPermission(client, "Manager", Permission);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key, null));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden, body);
		Assert.Equal("UnownableEntityNeededException", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("Entity TransactionEntity is ownable. Entity must be not ownable.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenFileIsBigThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		FilePatternEntity filePattern = await EnsureFilePattern(maxSize: 100);
		BankEnterpriseEntity bankEnterprise = await EnsureBankEnterprise();
		request.Content = Generate(new FileUploadProtectedParam(null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key, null));
		await EnsureRoleHasPermission(client, "Manager", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<ProblemDetails>(body, JsonOptions)), x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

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
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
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

	private async Task<FilePatternEntity> EnsureFilePattern(Type? entityType = null, string? propertyName = null, long maxSize = 100 * 1024) {
		entityType ??= typeof(BankEnterpriseEntity);
		propertyName ??= nameof(BankEnterpriseEntity.Logo);
		string key = $"{entityType.Name}.{propertyName}";

		if (await Session.Query<FilePatternEntity>().Where(x => x.Key == key).SingleOrDefaultAsync() is FilePatternEntity filePattern) {
			if (filePattern.MaxLength != maxSize) {
				filePattern.MaxLength = maxSize;
				await Session.UpdateAsync(filePattern);
			}

			return filePattern;
		}

		await Session.SaveOrUpdateAsync(Out(new FilePatternEntity { MaxLength = maxSize, AuthorizationExpression = string.Empty, EntityType = entityType.Name, Extensions = Extensions, Key = key, PropertyName = propertyName, DownloadMode = UploadedFileDownloadMode.Direct, }, out FilePatternEntity fp));
		return fp;
	}

	private async Task<TransactionEntity> EnsureTransaction(Guid ownerGlobalId) {
		if (await Session.Query<TransactionEntity>().Where(x => x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync() is TransactionEntity entity) {
			return entity;
		}

		await Session.SaveOrUpdateAsync(Out(out TransactionEntity e, new TransactionEntity { OwnerGlobalID = ownerGlobalId, }));
		return e;
	}

	private async Task<BankEnterpriseEntity> EnsureBankEnterprise() {
		if (await Session.Query<BankEnterpriseEntity>().SingleOrDefaultAsync() is BankEnterpriseEntity entity) {
			return entity;
		}

		BankEnterpriseEntity e = new();
		await Session.SaveOrUpdateAsync(e);
		return e;
	}
}