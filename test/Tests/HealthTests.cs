using Microsoft.AspNetCore.Hosting;
using System.Net;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class HealthTests(IntegrationTestFactory factory)
{
	public const string HealthUrl = "/app/health/status";

	[Fact]
	public async Task WhenCalledTokenlessThenReturnUnauthorized() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, HealthUrl);

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string body = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
		Assert.Empty(body);
	}

	[Fact]
	public async Task WhenCalledByCustomerThenReturnForbidden() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, HealthUrl);
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenCalledByManagerThenReturnSuccess() {
		// Arrange
		HttpClient client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using HttpRequestMessage request = new(HttpMethod.Get, HealthUrl);
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}
}