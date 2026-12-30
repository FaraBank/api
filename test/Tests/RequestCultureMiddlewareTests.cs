using Microsoft.AspNetCore.Http;
using No1.FaraBank.Api.Middlewares;
using System.Globalization;

namespace test.Tests;

public class RequestCultureMiddlewareTests
{
	[Fact]
	public async Task WhenAcceptLanguageIsPresentThenCurrentCultureIsSetForTheRequest() {
		// Arrange
		CultureInfo observedCulture = CultureInfo.InvariantCulture;
		CultureInfo observedUICulture = CultureInfo.InvariantCulture;
		CultureInfo before = CultureInfo.CurrentUICulture;
		RequestCultureMiddleware middleware = new(_ => {
			observedCulture = CultureInfo.CurrentCulture;
			observedUICulture = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();
		context.Request.Headers.AcceptLanguage = "fa-IR";

		// Act
		await middleware.InvokeAsync(context);

		// Assert
		Assert.Equal("fa-IR", observedCulture.Name);
		Assert.Equal("fa-IR", observedUICulture.Name);
		Assert.Equal(before, CultureInfo.CurrentUICulture);
	}

	[Fact]
	public async Task WhenAcceptLanguageListsSeveralCulturesThenHighestQualityKnownCultureIsUsed() {
		// Arrange
		CultureInfo observed = CultureInfo.InvariantCulture;
		RequestCultureMiddleware middleware = new(_ => {
			observed = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();
		context.Request.Headers.AcceptLanguage = "not-a-culture,en-US;q=0.8,fa-IR;q=0.9";

		// Act
		await middleware.InvokeAsync(context);

		// Assert
		Assert.Equal("fa-IR", observed.Name);
	}

	[Fact]
	public async Task WhenAcceptLanguageIsMissingThenDefaultCultureIsEnUS() {
		// Arrange
		CultureInfo before = CultureInfo.CurrentUICulture;
		CultureInfo observed = CultureInfo.InvariantCulture;
		RequestCultureMiddleware middleware = new(_ => {
			observed = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();

		// Act
		await middleware.InvokeAsync(context);

		// Assert
		Assert.Equal("en-US", observed.Name);
		Assert.Equal(before, CultureInfo.CurrentUICulture);
	}

	[Theory]
	[InlineData("en", "en-US")]
	[InlineData("fa", "fa-IR")]
	[InlineData("FA-ir", "fa-IR")]
	[InlineData("en-GB", "en-US")]
	[InlineData("fr-FR", "en-US")]
	[InlineData("*", "en-US")]
	[InlineData("fr-FR,fa;q=0.5", "fa-IR")]
	public async Task WhenAcceptLanguageIsNotExactlySupportedThenASupportedCultureIsUsed(string acceptLanguage, string expected) {
		// Arrange
		CultureInfo observed = CultureInfo.InvariantCulture;
		RequestCultureMiddleware middleware = new(_ => {
			observed = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();
		context.Request.Headers.AcceptLanguage = acceptLanguage;

		// Act
		await middleware.InvokeAsync(context);

		// Assert
		Assert.Equal(expected, observed.Name);
	}
}