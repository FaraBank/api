using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using No1.FaraBank.Api.LocalOnly;
using No1.SerilogTestSink;
using Serilog.Events;

namespace xTests;

public class JsonTests : IClassFixture<IntegrationTestFactory>
{
    private readonly HttpClient client;

    public JsonTests(IntegrationTestFactory factory) => client = factory.WithWebHostBuilder(builder => { builder.UseEnvironment("Xest"); }).CreateClient();

    [Fact]
    public async Task WhenEndpointCalledWithValidTextualEnumValueThenReturnsValidTextualEnumValue()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");

        // Act
        var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Contains("\"logLevel\": \"Trace\"", content);
    }

    [Fact]
    public async Task WhenEndpointCalledWithInvalidTextualEnumValueThenReturnsInputValidationError()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=Invalid");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task WhenEndpointCalledWithValidNumericalEnumValueThenReturnsValidTextualEnumValue()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=2");

        // Act
        var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Contains("\"logLevel\": \"Information\"", content);
    }

    [Fact]
    public async Task WhenEndpointCalledWithInvalidNumericalEnumValueThenReturnsInputValidationError()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level=10");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }
}