using Microsoft.Extensions.Diagnostics.HealthChecks;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.Logging;

namespace No1.FaraBank.Api.HealthChecks;

public class OpenSearchHealthCheck(IHttpClientFactory factory, OpenSearchConnectionConfig config) : IHealthCheck
{
	public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) {
		try {
			var client = factory.CreateClient(OpenSearchExtensions.OpenSearchKey);
			var resp = await client.GetAsync(config.HealthUrl, cancellationToken);
			if ((int)resp.StatusCode >= 200 && (int)resp.StatusCode <= 299) {
				return HealthCheckResult.Healthy();
			}

			var body = await resp.Content.ReadAsStringAsync(cancellationToken);
			return HealthCheckResult.Unhealthy($"Discover endpoint returned {(int)resp.StatusCode}: {body}");
		} catch (Exception ex) {
			return HealthCheckResult.Unhealthy(ex.Message, ex);
		}
	}
}