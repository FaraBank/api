using Microsoft.AspNetCore.Http;
using No1.FaraBank.Api.Middlewares;
using System.Globalization;

namespace test.Tests;

public class RequestCultureMiddlewareTests
{
	[Fact]
	public async Task WhenAcceptLanguageIsPresentThenCurrentCultureIsSetForTheRequest() {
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

		await middleware.InvokeAsync(context);

		Assert.Equal("fa-IR", observedCulture.Name);
		Assert.Equal("fa-IR", observedUICulture.Name);
		Assert.Equal(before, CultureInfo.CurrentUICulture);
	}

	[Fact]
	public async Task WhenAcceptLanguageListsSeveralCulturesThenHighestQualityKnownCultureIsUsed() {
		CultureInfo observed = CultureInfo.InvariantCulture;
		RequestCultureMiddleware middleware = new(_ => {
			observed = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();
		context.Request.Headers.AcceptLanguage = "not-a-culture,en-US;q=0.8,fa-IR;q=0.9";

		await middleware.InvokeAsync(context);

		Assert.Equal("fa-IR", observed.Name);
	}

	[Fact]
	public async Task WhenAcceptLanguageIsMissingThenDefaultCultureIsEnUS() {
		CultureInfo before = CultureInfo.CurrentUICulture;
		CultureInfo observed = CultureInfo.InvariantCulture;
		RequestCultureMiddleware middleware = new(_ => {
			observed = CultureInfo.CurrentUICulture;
			return Task.CompletedTask;
		});
		DefaultHttpContext context = new();
		context.Request.Headers["X-FB-CULTURE"] = "de-DE";
		context.Request.QueryString = new QueryString("?culture=de-DE");

		await middleware.InvokeAsync(context);

		Assert.Equal("en-US", observed.Name);
		Assert.Equal(before, CultureInfo.CurrentUICulture);
	}
}