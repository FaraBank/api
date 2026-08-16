using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using No1.FaraBank.Api.LocalOnly;
using System.Net;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class JsonTests(IntegrationTestFactory factory)
{
	private readonly HttpClient client = factory.WithWebHostBuilder(static builder => builder.UseEnvironment("test")).CreateClient();

	[Fact]
	public async Task WhenEndpointCalledWithValidTextualEnumValueThenReturnsValidTextualEnumValue() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string content = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Contains("\"logLevel\": \"Trace\"", content, StringComparison.InvariantCultureIgnoreCase);
	}

	[Fact]
	public async Task WhenEndpointCalledWithInvalidTextualEnumValueThenReturnsInputValidationError() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=Invalid");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task WhenEndpointCalledWithValidNumericalEnumValueThenReturnsValidTextualEnumValue() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=2");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);
		string content = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Contains("\"logLevel\": \"Information\"", content, StringComparison.InvariantCultureIgnoreCase);
	}

	[Fact]
	public async Task WhenEndpointCalledWithInvalidNumericalEnumValueThenReturnsInputValidationError() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=10");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}
}