using Microsoft.AspNetCore.Localization;
using Microsoft.Net.Http.Headers;
using System.Globalization;

namespace No1.FaraBank.Api.Middlewares;

public class RequestCultureMiddleware(RequestDelegate next)
{
	private static readonly CultureInfo DefaultCulture = CultureInfo.GetCultureInfo("en-US", predefinedOnly: true);

	public async Task InvokeAsync(HttpContext context) {
		ArgumentNullException.ThrowIfNull(context);

		CultureInfo culture = ReadAcceptLanguage(context.Request) ?? DefaultCulture;

		CultureInfo previousCulture = CultureInfo.CurrentCulture;
		CultureInfo previousUICulture = CultureInfo.CurrentUICulture;
		try {
			CultureInfo.CurrentCulture = culture;
			CultureInfo.CurrentUICulture = culture;
			context.Features.Set<IRequestCultureFeature>(new RequestCultureFeature(new RequestCulture(culture), provider: null));
			await next(context);
		} finally {
			CultureInfo.CurrentCulture = previousCulture;
			CultureInfo.CurrentUICulture = previousUICulture;
		}
	}

	private static CultureInfo? ReadAcceptLanguage(HttpRequest request) {
		foreach (StringWithQualityHeaderValue language in request.GetTypedHeaders().AcceptLanguage.OrderByDescending(static language => language.Quality ?? 1.0)) {
			string? name = language.Value.Value;
			if (name.IsUseless() || name.Equals("*", StringComparison.Ordinal)) {
				continue;
			}

			CultureInfo? culture = CreateCulture(name);
			if (culture is not null) {
				return culture;
			}
		}

		return null;
	}

	private static CultureInfo? CreateCulture(string cultureName) {
		try {
			return CultureInfo.GetCultureInfo(cultureName, predefinedOnly: true);
		} catch (CultureNotFoundException) {
			return null;
		}
	}
}