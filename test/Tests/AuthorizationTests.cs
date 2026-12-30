using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.SerilogTestSink;
using System.Net;
using System.Net.Http.Json;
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
		client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("test")).CreateClient();
		TestSerilogSink.LogEvents.Clear();
	}

	[Fact]
	public async Task WhenNotAuthenticatedThenReturnUnauthorized() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.NotExistedPermissionNeeded)}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedButPermissionDoesNotExistsThenReturnForbiddenAndLogPermissionAbsence() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.NotExistedPermissionNeeded)}");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<PermissionRequirementHandler>(nameof(PermissionRequirementHandler.LogPermissionNotFound)));
	}

	[Fact]
	public async Task WhenAuthenticatedButHasNotRequiredPermissionThenReturnForbidden() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ProtectedPermissionNeeded)}");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.CustomerUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.DoesNotContain(TestSerilogSink.LogEvents, x => x.Match<PermissionRequirementHandler>(nameof(PermissionRequirementHandler.LogPermissionNotFound)));
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionThenReturnSuccess() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.ProtectedPermissionNeeded)}");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionButAuthorizationExpressionFailsThenReturnForbidden() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.EvenIdNeeded)}?id=1");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthenticatedAndHasRequiredPermissionAndAlsoAuthorizationExpressionSucceedsThenReturnSuccess() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.EvenIdNeeded)}?id=2");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task WhenAuthorizationExpressionNotRecognizedThenLog() {
		// Arrange
		using HttpRequestMessage request = new(HttpMethod.Get, $"/LocalOnly/Test/{nameof(TestController.InvalidAuthzExpression)}?id=2");
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		request.Headers.Add("Authorization", $"Bearer {token}");

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.Contains(TestSerilogSink.LogEvents, x => x.Match<AuthorizationExpressionEvaluatorService>(nameof(AuthorizationExpressionEvaluatorService.LogEvaluationFailed)));
	}

	[Fact]
	public async Task WhenAuthorizationExpressionIsFromBodyThenProcessIt() {
		// Arrange
		string token = await KeyCloakUtility.Token(factory, EndpointTestBase.AdminUser, "password");
		using HttpRequestMessage request = new(HttpMethod.Post, $"/LocalOnly/Test/{nameof(TestController.AuthzOnComplexParam)}");
		request.Headers.Add("Authorization", $"Bearer {token}");
		request.Content = JsonContent.Create(new SampleModel(10, Guid.NewGuid(), "Text", LogLevel.Trace));

		// Act
		HttpResponseMessage response = await client.SendAsync(request);

		// Assert
		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}
}