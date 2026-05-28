using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.TestsCommons;
using No1.SerilogTestSink;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace xTests;

public class LoggingTests : IClassFixture<IntegrationTestFactory>
{
	private readonly HttpClient client;

	public LoggingTests(IntegrationTestFactory factory) {
		TestSerilogSink.LogEvents.Clear();
		client = factory.WithWebHostBuilder(builder => { builder.UseEnvironment("Xest"); }).CreateClient();
	}

	[Fact]
	public async Task WhenTraceMessageLogPostedThenLoggerSkips() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogTrace));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.True(TestSerilogSink.LogEvents.Any());
		Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogTrace)));
	}

	[Fact]
	public async Task WhenDebugMessageLogPostedThenLoggerSkips() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogDebug));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.True(TestSerilogSink.LogEvents.Any());
		Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogDebug)));
	}

	[Fact]
	public async Task WhenInfromationMessageLogPostedThenLoggerPersist() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogInformation));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogInformation)));
	}

	[Fact]
	public async Task WhenWarningMessageLogPostedThenLoggerPersist() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogWarning));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogWarning)));
	}

	[Fact]
	public async Task WhenErrorMessageLogPostedThenLoggerPersist() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogError));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogError)));
	}

	[Fact]
	public async Task WhenCriticalMessageLogPostedThenLoggerPersist() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogCritical));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<TestLogTemplates>(nameof(TestLogTemplates.LogCritical)));
	}

	[Fact]
	public async Task WhenAnEndpointGetCalledThenRequestWillBeLogged() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.LogCritical));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.MessageTemplate.Text == "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms");
	}

	[Fact]
	public async Task WhenAnEndpointThrowsExceptionThenExceptionWillBeLogged() {
		// Arrange
		var request = new HttpRequestMessage(HttpMethod.Get, "/LocalOnly/Test/" + nameof(TestController.ThrowException));

		// Act
		var response = await client.SendAsync(request);

		// Assert
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Level == LogEventLevel.Error && x.Exception?.GetType() == typeof(Exception));
	}
}