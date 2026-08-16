using Microsoft.AspNetCore.Cors.Infrastructure;
using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public class CorsConfig : IConfig
{
	public TimeSpan PreflightMaxAge { get; set; }

	public bool Credentials { get; set; }

	public bool WildcardSubdomains { get; set; }

	public string[] Origins { get; set; } = [];

	public string[] Methods { get; set; } = [];

	public string[] Headers { get; set; } = [];

	public string[] ExposedHeaders { get; set; } = [];

	public static CorsConfig Get(IConfiguration configuration) {
		CorsConfig cfg = new();
		configuration.GetSection(nameof(CorsConfig)).Bind(cfg);
		return cfg;
	}

	public void Config(CorsPolicyBuilder policy) {
		policy.SetPreflightMaxAge(PreflightMaxAge);

		if (Origins.IsUsable()) {
			policy.WithOrigins(Origins);
		}

		if (Methods.IsUsable()) {
			policy.WithMethods(Methods);
		}

		if (Headers.IsUsable()) {
			policy.WithHeaders(Headers);
		}

		if (ExposedHeaders.IsUsable()) {
			policy.WithExposedHeaders(ExposedHeaders);
		}

		if (Credentials) {
			policy.AllowCredentials();
		} else {
			policy.DisallowCredentials();
		}

		if (WildcardSubdomains) {
			policy.SetIsOriginAllowedToAllowWildcardSubdomains();
		}
	}
}