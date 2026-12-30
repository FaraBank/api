using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Shared;
using System.Net;
using System.Text.Json;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class CurrentProfileTests(IntegrationTestFactory factory)
{
	[Fact]
	public async Task WhenAuthenticatedWithValidTokenThenReturnDetails() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		JsonSerializerOptions jsonOptions = factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();
		LoggedInUser? result = JsonSerializer.Deserialize<LoggedInUser>(body, jsonOptions);

		// Assert
		Assert.NotNull(result);
		Assert.Equal("bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035", result.GlobalID.ToString());
		Assert.Equal(EndpointTestBase.CustomerUser, result.Email);
		Assert.Equal("Fara Bank", result.Name);
		Assert.Null(result.Phone);
	}

	[Fact]
	public async Task WhenTokenIsIssuedByPrivateRealmUrlThenItIsRejected() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");
		string token = await KeyCloakUtility.Token(factory.PrivateKcUrl(), "fab", "SwaggerUI", string.Empty, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	[Theory]
	[InlineData(true, HttpStatusCode.OK)]
	[InlineData(false, HttpStatusCode.NoContent)]
	public async Task WhenTokenIsIssuedForClientThenItIsAcceptedOnlyIfClientIsListed(bool isListed, HttpStatusCode expected) {
		// Arrange
		const string clientId = "KMP$AND";
		string clientKey = factory.Services.GetRequiredService<IConfiguration>()
			.GetSection($"{nameof(AuthConfig)}:{nameof(AuthConfig.Clients)}")
			.GetChildren()
			.Single(x => x.Value == clientId)
			.Path;
		HttpClient client = factory.WithWebHostBuilder(builder => {
			builder.UseEnvironment("test");
			if (!isListed) {
				builder.UseSetting(clientKey, "Unlisted");
			}
		}).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");
		string token = await KeyCloakUtility.Token(factory.KcUrl(), "fab", clientId, string.Empty, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(expected, response.StatusCode);
	}

	[Fact]
	public async Task WhenAnonymousRequestThenReturnNoContent() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, "/v1/Public/Current/Profile");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		Assert.Empty(body);
	}
}