using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using No1.FaraBank.Api.LocalOnly;
using No1.SerilogTestSink;
using Serilog.Events;

namespace xTests;

public class LoggingTests : IClassFixture<IntegrationTestFactory>
{
    private readonly HttpClient client;

    public LoggingTests(IntegrationTestFactory factory)
    {
        TestSerilogSink.LogEvents.Clear();
        client = factory.WithWebHostBuilder(builder => { builder.UseEnvironment("Xest"); }).CreateClient();
    }

    [Fact]
    public async Task WhenTraceMessageLogPostedThenLoggerSkips()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Trace}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.True(TestSerilogSink.LogEvents.Any());
        Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogTrace)));
    }

    [Fact]
    public async Task WhenDebugMessageLogPostedThenLoggerSkips()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Debug}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.True(TestSerilogSink.LogEvents.Any());
        Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogDebug)));
    }

    [Fact]
    public async Task WhenInformationMessageLogPostedThenLoggerPersist()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Information}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogInformation)));
    }

    [Fact]
    public async Task WhenWarningMessageLogPostedThenLoggerPersist()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Warning}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogWarning)));
    }

    [Fact]
    public async Task WhenErrorMessageLogPostedThenLoggerPersist()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Error}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogError)));
    }

    [Fact]
    public async Task WhenCriticalMessageLogPostedThenLoggerPersist()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Critical}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogCritical)));
    }

    [Fact]
    public async Task WhenAnEndpointGetCalledThenRequestWillBeLogged()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.Log)}/?level={LogLevel.Information}");

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.MessageTemplate.Text == "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms");
    }

    [Fact]
    public async Task WhenAnEndpointThrowsExceptionThenExceptionWillBeLogged()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.ThrowException));

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Contains(TestSerilogSink.LogEvents, x => x.Level == LogEventLevel.Error && x.Exception?.GetType() == typeof(Exception));
    }
}