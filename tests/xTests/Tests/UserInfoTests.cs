using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Shared;
using No1.SerilogTestSink;
using Serilog.Events;
using System.Net.Http.Json;
using xTests.Core;

namespace xTests.Tests;

public class UserInfoTests(IntegrationTestFactory factory) : IClassFixture<IntegrationTestFactory>
{
	[Fact]
	public async Task WhenAuthenticatedWithValidTokenThenReturnDetails() {
		// Arrange
		var client = factory.WithWebHostBuilder(builder => {
			builder.UseEnvironment("Xest");
		}).CreateClient();
		var request = new HttpRequestMessage(HttpMethod.Get, $"/Client/Profile");
		var token = await KeyClockUtility.Token(new HttpClient(), factory.KcUrl(), "fb", "SwaggerUI", "UBZJJQiHzv8L5dk1X5mEAK8nFoFrWD41", "id@fb.ir", "password");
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
}