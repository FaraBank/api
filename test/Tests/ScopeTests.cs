using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using No1.FaraBank.Api.LocalOnly;
using No1.SerilogTestSink;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class ScopeTests : IClassFixture<TransactionFixture>
{
	private readonly HttpClient client;

	private readonly IntegrationTestFactory factory;

	public ScopeTests(IntegrationTestFactory factory) {
		ArgumentNullException.ThrowIfNull(factory);
		this.factory = factory;
		TestSerilogSink.LogEvents.Clear();
		this.client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
	}

	[Fact]
	public async Task WhenUnauthenticatedRequestThenReturnForbiddenEvenIfEndpointAllowedAnonymous() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ScopedCreate)}?ownerId={Guid.Empty}&title=val");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenScopeAppliedOnParameterThenParameterWillBeChanged() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ScopedCreate)}?ownerId={Guid.Empty}&title=the");
		var token = await KeyCloakUtility.Token(this.factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal("the@bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035", body);
	}

	[Fact]
	public async Task WhenScopeAppliedOnParameterPartiallyThenParameterWillBeChangePartially() {
		// Arrange
		var sampleModel = new SampleModel(0, Guid.Empty, "Text", LogLevel.Trace);
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/LocalOnly/Test/{nameof(TestController.ScopedList)}") {
			Content = JsonContent.Create(sampleModel),
		};

		// login with customer that enables GlobalID change.
		var token = await KeyCloakUtility.Token(this.factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var jsonOptions = this.factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<SampleModel>(body, jsonOptions);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(result);
		Assert.Equal(42, result.ID);

		// Not Guid.Empty
		Assert.Equal(Guid.Parse("bcf62c5d-8cf2-4f9f-9d0e-4b27adfee035"), result.GlobalID);
		Assert.Equal("Text", result.Text);
	}

	[Fact]
	public async Task WhenScopeAppliedOnParameterConditionallyWithFalseResultThenParameterWontChange() {
		// Arrange
		var sampleModel = new SampleModel(0, Guid.Empty, "Text", LogLevel.Trace);
		using var request = new HttpRequestMessage(HttpMethod.Post, $"/LocalOnly/Test/{nameof(TestController.ScopedList)}") {
			Content = JsonContent.Create(sampleModel),
		};

		// login with manager that disables GlobalID change.
		var token = await KeyCloakUtility.Token(this.factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");
		var jsonOptions = this.factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;

		// Act
		var response = await this.client.SendAsync(request);
		var body = await response.Content.ReadAsStringAsync();
		var result = JsonSerializer.Deserialize<SampleModel>(body, jsonOptions);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(result);
		Assert.Equal(42, result.ID);
		Assert.Equal(Guid.Empty, result.GlobalID);
		Assert.Equal("Text", result.Text);
	}
}