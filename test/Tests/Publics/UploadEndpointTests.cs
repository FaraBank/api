using Amazon.S3;
using Amazon.S3.Model;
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

namespace test.Tests.Publics;

[Collection(nameof(IntegrationTestCollectionDefinition))]
[SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "_")]
[SuppressMessage("Assertions", "xUnit2024:Do not use boolean asserts for simple equality tests", Justification = "_")]
public class UploadEndpointTests(IntegrationTestFactory factory) : EndpointTestBase(factory), IAsyncLifetime
{
	private const string EndpointUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Files";

	private const Permissions Permission = Permissions.PublicFileUpload;

	private const string Extensions = "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic|svg";

	private readonly JsonSerializerOptions jsonOptions = factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;

	private readonly Guid ownerGlobalId = Guid.Parse("bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035");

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
		request.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleTextFile, Guid.NewGuid(), "TransactionEntity.Picture"));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task WhenAuthenticatedButWithoutProperPermissionThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleTextFile, Guid.NewGuid(), "TransactionEntity.Picture"));
		});
		await EnsureRoleHasNotPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenProvideOwnerGlobalIdEvenLoggedInUserIdThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(ownerGlobalId, null, TestFile.SampleTextFile, Guid.NewGuid(), "TransactionEntity.Picture"));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenAuthenticatedWithProperPermissionThenExecuteEndpoint() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleTextFile, Guid.NewGuid(), "TransactionEntity.Picture"));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		VerifyResponseStatusExcept(response, body, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentPatternThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleTextFile, Guid.NewGuid(), "TransactionEntity.Picture"));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("StaticEntityNotFoundException<FilePatternEntity>", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual("FilePatternEntity with property Key `TransactionEntity.Picture` could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenRequestedWithNonPresentEntityGlobalIdThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		Guid entityGlobalId = Guid.NewGuid();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, entityGlobalId, filePattern.Key));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("DynamicEntityNotFoundException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual($"TransactionEntity with GlobalID: {entityGlobalId} could not be found.", result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileIsEmptyThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		Guid entityGlobalId = Guid.NewGuid();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleEmptyFile, entityGlobalId, filePattern.Key));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("EmptyFileUploadedException", result.Extensions["exceptionType"]?.ToString());
		VerifyTextsAreEqual(string.Empty, result.Extensions["exceptionMessage"]?.ToString()!);
	}

	[Fact]
	public async Task WhenFileExtensionIsNotSupportedThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleTextFile, transaction.GlobalID, filePattern.Key));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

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
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SampleExtlessFile, transaction.GlobalID, filePattern.Key));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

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
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName().Init(it => {
			it.Headers.Add("Authorization", $"Bearer {token}");
			it.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));
		});
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		FilePublicPortable result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FilePublicPortable>(body, jsonOptions)), x => throw new DeserializeException<FilePublicPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Equal(1, await Session.Query<FileEntity>().Where(x => x.GlobalID == result.GlobalID).CountAsync());
		Assert.Equal(1, await Session.Query<FileVersionEntity>().Where(x => x.File.GlobalID == result.GlobalID).CountAsync());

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
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		await EnsureRoleHasPermission(client, "Customer", Permission);

		using HttpRequestMessage arrangeRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arrangeRequest.Headers.Add("Authorization", $"Bearer {token}");
		arrangeRequest.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));
		FilePublicPortable uploaded = await GetResponseAsync<FilePublicPortable>(client, arrangeRequest, jsonOptions);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadPublicParams(null, /*New file is allowed when current file is provided.*/uploaded.GlobalID, TestFile.SampleSVGFile.Value, transaction.GlobalID, filePattern.Key));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		FilePublicPortable result = TryCatch(() => Exec(() => JsonSerializer.Deserialize<FilePublicPortable>(body, jsonOptions)), x => throw new DeserializeException<FilePublicPortable>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.OK, body);
		Assert.Equal(1, await Session.Query<FileEntity>().Where(x => x.GlobalID == result.GlobalID).CountAsync());
		Assert.Equal(2, await Session.Query<FileVersionEntity>().Where(x => x.File.GlobalID == result.GlobalID).CountAsync());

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
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		await EnsureRoleHasPermission(client, "Customer", Permission);

		using HttpRequestMessage arrangeRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		arrangeRequest.Headers.Add("Authorization", $"Bearer {token}");
		arrangeRequest.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));
		FilePublicPortable uploaded = await GetResponseAsync<FilePublicPortable>(client, arrangeRequest, jsonOptions);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadPublicParams(null, /*New file is not allowed when current file is not provided.*/null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));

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
	public async Task WhenEntityOwnedByOthersThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern();
		TransactionEntity transaction = await EnsureTransaction(Guid.NewGuid());
		await EnsureRoleHasPermission(client, "Customer", Permission);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden, body);
		Assert.Equal("UnmatchedEntityOwnerException", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal("You are not allowed to upload file for others.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenUploadingFileForUnownableEntityThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		FilePatternEntity filePattern = await EnsureFilePattern(typeof(BankEnterpriseEntity), nameof(BankEnterpriseEntity.Logo));
		BankEnterpriseEntity bankEnterprise = await EnsureBankEnterprise();
		await EnsureRoleHasPermission(client, "Customer", Permission);

		using HttpRequestMessage actRequest = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		actRequest.Headers.Add("Authorization", $"Bearer {token}");
		actRequest.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, bankEnterprise.GlobalID, filePattern.Key));

		// Act
		HttpResponseMessage response = await client.SendAsync(actRequest);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.Forbidden, body);
		Assert.Equal("OwnableEntityNeededException", result.Extensions["exceptionType"]?.ToString());
		Assert.Equal($"Entity BankEnterpriseEntity is not ownable. Then providing owner {ownerGlobalId} is not allowed.", result.Extensions["exceptionMessage"]?.ToString());
	}

	[Fact]
	public async Task WhenFileIsBigThenReturnBadRequest() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl).WithTestName();
		string token = await KeyCloakUtility.Token(factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		FilePatternEntity filePattern = await EnsureFilePattern(maxSize: 100);
		TransactionEntity transaction = await EnsureTransaction(ownerGlobalId);
		request.Content = Generate(new FileUploadPublicParams(null, null, TestFile.SamplePNGFile.Value, transaction.GlobalID, filePattern.Key));
		await EnsureRoleHasPermission(client, "Customer", Permission);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails result = TryCatch(() => JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions)!, x => throw new DeserializeException<ProblemDetails>(response.StatusCode, body, x));

		// Assert
		Assert.NotNull(result);
		Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
		Assert.Equal("BigFileUploadedException", result.Extensions["exceptionType"]?.ToString());
	}

	private static MultipartFormDataContent Generate(FileUploadPublicParams param) {
		return new MultipartFormDataContent().Init(it => {
			InsertContent(it, nameof(FileUploadPublicParams.OwnerGlobalID), param.OwnerGlobalID.ToString() ?? string.Empty);
			InsertContent(it, nameof(FileUploadPublicParams.GlobalID), param.GlobalID.ToString() ?? string.Empty);
			InsertContent(it, nameof(FileUploadPublicParams.EntityGlobalID), param.EntityGlobalID.ToString() ?? string.Empty);
			InsertContent(it, nameof(FileUploadPublicParams.PatternKey), param.PatternKey);
			if (param.File is TestFile testFile) {
				InsertFile(it, nameof(FileUploadPublicParams.File), testFile.Content, testFile.FileName, testFile.MimeType);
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
		entityType ??= typeof(TransactionEntity);
		propertyName ??= nameof(TransactionEntity.Picture);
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