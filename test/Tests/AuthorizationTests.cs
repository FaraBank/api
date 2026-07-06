using Microsoft.AspNetCore.Hosting;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Services.Security.Authz;
using No1.FaraBank.Api.Services.Security.RequirementHandlers;
using No1.SerilogTestSink;
using System.Net;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class AuthorizationTests
{
	private readonly HttpClient client;

	private readonly IntegrationTestFactory factory;

	public AuthorizationTests(IntegrationTestFactory factory) {
		ArgumentNullException.ThrowIfNull(factory);
		this.factory = factory;
		this.client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		TestSerilogSink.LogEvents.Clear();
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.NotExistedPermissionNeeded)}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedButPermissionDoesNotExistsThenReturnForbiddenAndLogPermissionAbsence() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.NotExistedPermissionNeeded)}");
		var token = await KeyCloakUtility.Token(this.factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<PermissionRequirementHandler>(nameof(PermissionRequirementHandler.LogPermissionNotFound)));
	}

	[Fact]
	public async Task WhenAuthenticatedButHasNotRequiredPermissionThenReturnForbidden() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ProtectedPermissionNeeded)}");
		var token = await KeyCloakUtility.Token(this.factory, "cm@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<PermissionRequirementHandler>(nameof(PermissionRequirementHandler.LogPermissionNotFound)));
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionThenReturnSuccess() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ProtectedPermissionNeeded)}");
		var token = await KeyCloakUtility.Token(this.factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionButAuthorizationExpressionFailsThenReturnForbidden() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.EvenIdNeeded)}?id=1");
		var token = await KeyCloakUtility.Token(this.factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionAndAlsoAuthorizationExpressionSucceedsThenReturnSuccess() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.EvenIdNeeded)}?id=2");
		var token = await KeyCloakUtility.Token(this.factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthorizationExpressionNotRecognizedThenReturnForbiddenAndLog() {
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.InvalidAuthzExpression)}?id=2");
		var token = await KeyCloakUtility.Token(this.factory, "mg@fb.ir", "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		var response = await this.client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<AuthorizationExpressionHandler>(nameof(AuthorizationExpressionHandler.LogEvaluationFailed)));
	}
}