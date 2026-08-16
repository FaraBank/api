using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NHibernate;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using No1.SerilogTestSink;
using NodaTime;
using System.Net;
using System.Text.Json;
using test.Core;
using ClientVersionCheckFilter = No1.FaraBank.Api.Modules.Client.ClientVersionCheckFilter;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class ClientVersionTests : IAsyncLifetime
{
	private readonly HttpClient client;

	private readonly IClientsVersionsCache clientsVersions;

	private readonly JsonSerializerOptions jsonOptions;

	private readonly ISession session;

	public ClientVersionTests(IntegrationTestFactory factory) {
		ArgumentNullException.ThrowIfNull(factory);
		TestSerilogSink.LogEvents.Clear();
		client = factory.WithWebHostBuilder(builder => {
			builder.UseEnvironment("test");

			builder.UseSetting($"{nameof(ClientConfig)}:{nameof(ClientConfig.CheckForVersion)}", "true");
		}).CreateClient();
		jsonOptions = factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
		clientsVersions = factory.Services.GetRequiredService<IClientsVersionsCache>();
		session = factory.Services.GetRequiredService<ISession>();
	}

	public async Task InitializeAsync() {
		await ResetAsync(session);
		clientsVersions.ClearCache();
	}

	public async Task DisposeAsync() {
		await Task.CompletedTask.ConfigureAwait(false);
	}

	[Fact]
	public async Task WhenClientDoesNotProvideClientVersionThenReturnBadRequest() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UnspecifiedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenThereIsNoClientInDatabaseThenSkipClientCheck() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");
		await session.CreateQuery($"update  {nameof(ClientEntity)} set {nameof(ClientEntity.LatestVersion)} = null").ExecuteUpdateAsync();
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(EndpointsVersionClientEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientVersionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientEntity)}");
		await session.FlushAsync();
		clientsVersions.ClearCache();

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<ClientVersionCheckFilter>(nameof(ClientVersionCheckFilter.LogNoVersionDefined)));
	}

	[Fact]
	public async Task WhenInvalidClientSentThenReturnBadRequest() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Debug}");
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, string.Join("-", Enumerable.Repeat("_", 129)));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UnsupportedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenUndefinedClientVersionProvidedThenReturnBadRequest() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Information}");
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, "UndefinedClient");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UndefinedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenDeprecardClientSpecifiedThenReturnUpgradeResponseHeader() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Warning}");
		ClientEntity testClient = new() { Name = "Deprecard", };
		await session.SaveAsync(testClient);
		ClientVersionEntity testVersion = new() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/1",
			Deprecation = SystemClock.Instance.GetCurrentInstant(),
			Expiration = SystemClock.Instance.GetCurrentInstant().Plus(Duration.FromDays(10)),
			VersionCode = "One",
			VersionNumber = 1,
		};
		await session.SaveAsync(testVersion);
		ClientVersionEntity latestVersion = new() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/2",
			Deprecation = null,
			Expiration = null,
			VersionCode = "Two",
			VersionNumber = 2,
		};
		await session.SaveAsync(latestVersion);
		testClient.LatestVersion = latestVersion;
		await session.SaveOrUpdateAsync(testClient);
		await session.FlushAsync();
		clientsVersions.ClearCache();
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, testVersion.VersionKey);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		KeyValuePair<string, IEnumerable<string>> responseHeader = response.Headers.FirstOrDefault(x => x.Key == ClientVersionCheckFilter.ClientVersionHeaderKey);
		Assert.NotEmpty(responseHeader.Value);
		Assert.Single(responseHeader.Value);
		Assert.Equal($"status=deprecated&exp={testVersion.Expiration}&link={latestVersion.DownloadLink}", responseHeader.Value.First());
	}

	[Fact]
	public async Task WhenExpiredClientSpecifiedThenReturnBadRequest() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Warning}");
		ClientEntity testClient = new() { Name = "Deprecard", };
		await session.SaveAsync(testClient);
		ClientVersionEntity testVersion = new() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/1",
			Deprecation = SystemClock.Instance.GetCurrentInstant(),
			Expiration = SystemClock.Instance.GetCurrentInstant(),
			VersionCode = "One",
			VersionNumber = 1,
		};
		await session.SaveAsync(testVersion);
		ClientVersionEntity latestVersion = new() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/2",
			Deprecation = null,
			Expiration = null,
			VersionCode = "Two",
			VersionNumber = 2,
		};
		await session.SaveAsync(latestVersion);
		testClient.LatestVersion = latestVersion;
		await session.SaveOrUpdateAsync(testClient);
		await session.FlushAsync();
		clientsVersions.ClearCache();
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, testVersion.VersionKey);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.UpgradeRequired, response.StatusCode);
		Assert.Equal("ExpiredClientVersionException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhendSpecifiedClientDoesNotSupportRequestedEndpointsVersionThenReturnBadRequest() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");
		await session.DeleteAsync("from EndpointsVersionClientEntity");
		await session.FlushAsync();
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, "SWAGGER#1");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.UpgradeRequired, response.StatusCode);
		Assert.Equal("ClientVersionEndpointVersionSupportException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhendSpecifiedClientRequestedEndpointsVersionThenReturnSuccess() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, "SWAGGER#1");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		ProblemDetails? result = JsonSerializer.Deserialize<ProblemDetails>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.UpgradeRequired, response.StatusCode);
		Assert.Equal("ClientVersionEndpointVersionSupportException", result.Extensions["exceptionType"]?.ToString());
	}
}