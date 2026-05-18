namespace No1.FaraBank.Api.Extensions;

public static class ConfigurationExtensions
{
	public static bool ProcessDockerSecretFile(this IConfiguration configuration, string key) {
		var value = configuration[key];

		if (string.IsNullOrWhiteSpace(value)) {
			return false;
		}

		// If value looks like a Docker secret file path
		if (value.StartsWith("/run/secrets/") && File.Exists(value)) {
			configuration[key] = File.ReadAllText(value).Trim();
			return true;
		} else {
			return false;
		}
	}
}