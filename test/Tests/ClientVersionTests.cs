using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NHibernate.Linq;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Models.Client;
using No1.FaraBank.Api.Services.Client;
using No1.SerilogTestSink;
using NodaTime;
using Serilog.Events;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class ClientVersionTests : IClassFixture<TransactionFixture>
{
	private readonly HttpClient client;

	private readonly JsonSerializerOptions jsonOptions;

	private readonly NHibernate.ISession session;

	private readonly IClientsVersionsCache clientsVersions;

	public ClientVersionTests(IntegrationTestFactory factory) {
		ArgumentNullException.ThrowIfNull(factory);
		TestSerilogSink.LogEvents.Clear();
		this.client = factory.WithWebHostBuilder(builder => {
			builder.UseEnvironment("test");

			builder.UseSetting($"{nameof(ClientConfig)}:{nameof(ClientConfig.CheckForVersion)}", "true");
		}).CreateClient();
		this.jsonOptions = factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;
		this.session = factory.Services.GetRequiredService<NHibernate.ISession>();
		this.clientsVersions = factory.Services.GetRequiredService<IClientsVersionsCache>();
	}

	[Fact]
	public async Task WhenClientDoesNotProvideClientVersionThenReturnBadRequest() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UnspecifiedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenThereIsNoClientInDatabaseThenSkipClientCheck() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");
		await this.session.DeleteAsync("from ClientPlatformEntity");
		await this.session.FlushAsync();
		await this.session.DeleteAsync("from EndpointsVersionClientEntity");
		await this.session.FlushAsync();
		await this.session.CreateQuery("update ClientEntity set LatestVersion = null").ExecuteUpdateAsync();
		await this.session.FlushAsync();
		await this.session.DeleteAsync("from ClientVersionEntity");
		await this.session.FlushAsync();
		await this.session.DeleteAsync("from ClientEntity");
		await this.session.FlushAsync();
		await this.session.DeleteAsync("from PlatformEntity");
		await this.session.FlushAsync();
		Assert.Equal(0, await this.session.Query<ClientPlatformEntity>().CountAsync());
		Assert.Equal(0, await this.session.Query<EndpointsVersionClientEntity>().CountAsync());
		Assert.Equal(0, await this.session.Query<ClientVersionEntity>().CountAsync());
		Assert.Equal(0, await this.session.Query<ClientEntity>().CountAsync());
		Assert.Equal(0, await this.session.Query<PlatformEntity>().CountAsync());
		this.clientsVersions.ClearCache();

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<ClientVersionCheckFilter>(nameof(ClientVersionCheckFilter.LogNoVersionDefined)));
	}

	[Fact]
	public async Task WhenInvalidClientSentThenReturnBadRequest() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Debug}");
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, Enumerable.Repeat("_", 128));

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UnsupportedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenUndefinedClientVersionProvidedThenReturnBadRequest() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Information}");
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, "UndefinedClient");

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("UndefinedClientException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenDeprecardClientSpecifiedThenReturnUpgradeResponseHeader() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Warning}");
		var testClient = new ClientEntity() { Name = "Deprecard" };
		await this.session.SaveAsync(testClient);
		var testVersion = new ClientVersionEntity() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/1",
			Deprecation = SystemClock.Instance.GetCurrentInstant(),
			Expiration = SystemClock.Instance.GetCurrentInstant().Plus(Duration.FromDays(10)),
			VersionCode = "One",
			VersionNumber = 1,
		};
		await this.session.SaveAsync(testVersion);
		var latestVersion = new ClientVersionEntity() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/2",
			Deprecation = null,
			Expiration = null,
			VersionCode = "Two",
			VersionNumber = 2,
		};
		await this.session.SaveAsync(latestVersion);
		testClient.LatestVersion = latestVersion;
		await this.session.SaveOrUpdateAsync(testClient);
		await this.session.FlushAsync();
		this.clientsVersions.ClearCache();
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, testVersion.VersionKey);

		// Act
		var response = await this.client.SendAsync(request);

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
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Warning}");
		var testClient = new ClientEntity() { Name = "Deprecard" };
		await this.session.SaveAsync(testClient);
		var testVersion = new ClientVersionEntity() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/1",
			Deprecation = SystemClock.Instance.GetCurrentInstant(),
			Expiration = SystemClock.Instance.GetCurrentInstant(),
			VersionCode = "One",
			VersionNumber = 1,
		};
		await this.session.SaveAsync(testVersion);
		var latestVersion = new ClientVersionEntity() {
			Client = testClient,
			DownloadLink = "http://fb.ir/get/2",
			Deprecation = null,
			Expiration = null,
			VersionCode = "Two",
			VersionNumber = 2,
		};
		await this.session.SaveAsync(latestVersion);
		testClient.LatestVersion = latestVersion;
		await this.session.SaveOrUpdateAsync(testClient);
		await this.session.FlushAsync();
		this.clientsVersions.ClearCache();
		request.Headers.Add(ClientVersionCheckFilter.ClientVersionHeaderKey, testVersion.VersionKey);

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<ProblemDetails>(body, this.jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(HttpStatusCode.UpgradeRequired, response.StatusCode);
		Assert.Equal("ExpiredClientVersionException", result.Extensions["exceptionType"]?.ToString());
	}

	[Fact]
	public async Task WhenCriticalMessageLogPostedThenLoggerPersist() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Critical}");

		// Act
		_ = await this.client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogCritical)));
	}

	[Fact]
	public async Task WhenAnEndpointGetCalledThenRequestWillBeLogged() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Information}");

		// Act
		_ = await this.client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.MessageTemplate.Text == "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms");
	}

	[Fact]
	public async Task WhenAnEndpointThrowsExceptionThenExceptionWillBeLogged() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.ThrowException));

		// Act
		_ = await this.client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Level == LogEventLevel.Error && x.Exception?.GetType() == typeof(Exception));
	}
}