using Microsoft.AspNetCore.Localization;
using Microsoft.Net.Http.Headers;
using System.Globalization;

namespace No1.FaraBank.Api.Middlewares;

public class RequestCultureMiddleware(RequestDelegate next)
{
	// Used when the client asks for no supported culture.
	private static readonly CultureInfo DefaultCulture = CultureInfo.GetCultureInfo("en-US", predefinedOnly: true);

	// Localized resources are stored with exactly these cultures.
	private static readonly CultureInfo[] SupportedCultures = [
		DefaultCulture,
		CultureInfo.GetCultureInfo("fa-IR", predefinedOnly: true),
	];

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
			if (name.IsUseless()) {
				continue;
			}

			CultureInfo? culture = FindSupportedCulture(name);
			if (culture is not null) {
				return culture;
			}
		}

		return null;
	}

	// An exact match wins. Otherwise the language decides, so "en" and "en-GB" become "en-US".
	private static CultureInfo? FindSupportedCulture(string name) {
		string language = name.Split('-')[0];
		return SupportedCultures.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
			?? SupportedCultures.FirstOrDefault(x => x.TwoLetterISOLanguageName.Equals(language, StringComparison.OrdinalIgnoreCase));
	}
}