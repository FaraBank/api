using Microsoft.Extensions.Configuration;
using No1.asp.NET.Commons.Utility;
using System;
using System.Linq;

namespace No1.FaraBank.Api.Config;

public record HealthConfig(bool Enabled, string[] RequiredHosts, string SecurityExpression, string Url = "/app/health/status")
{
	public static HealthConfig Get(IConfiguration configuration) {
		var section = configuration.GetSection(nameof(HealthConfig));
		if (!section.Exists()) {
			throw new InvalidOperationException($"Configuration section '{nameof(HealthConfig)}' is missing.");
		}

		// Read primitive values
		var enabled = section.GetValue<bool>(nameof(Enabled));
		var securityExpression = section.GetValue<string>(nameof(SecurityExpression)) ?? string.Empty;
		var url = section.GetValue<string>(nameof(Url)) ?? "/app/health/status";

		// Handle RequiredHosts robustly: can be an array, a single string, a comma-separated string, or missing
		var reqSection = section.GetSection(nameof(RequiredHosts));
		string[] requiredHosts = ConfigurationUtility.ReadStringArray(reqSection);

		return new HealthConfig(enabled, requiredHosts, securityExpression, url);
	}
}