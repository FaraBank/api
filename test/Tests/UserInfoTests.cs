using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.Shared;
using System.Net;
using System.Net.Http.Json;
using test.Core;

namespace test.Tests;

public class UserInfoTests(IntegrationTestFactory factory) : IClassFixture<IntegrationTestFactory>
{
	[Fact]
	public async Task WhenAuthenticatedWithValidTokenThenReturnDetails() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/Current/Profile");
		var token = await KeyCloakUtility.Token(factory, "id@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await client.SendAsync(request);
		var result = await response.Content.ReadFromJsonAsync<LoggedInUser>();

		// Assert
		Assert.NotNull(result);
		Assert.Equal("bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035", result.GlobalID.ToString());
		Assert.Equal("id@fb.ir", result.Email);
		Assert.Equal("Fara Bank", result.Name);
		Assert.Null(result.Phone);
	}

	[Fact]
	public async Task WhenAnonymousRequestThenReturnNoContent() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/Current/Profile");

		// Act
		var response = await client.SendAsync(request);
		var result = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		Assert.Empty(result);
	}
}