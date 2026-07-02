using Microsoft.AspNetCore.Mvc.Filters;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Exceptions.Client;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Services.Client;

public partial class ClientVersionCheckFilter(IClientsVersionsCache clientsVersions, ILogger<ClientVersionCheckFilter> logger, IClockContract clock) : IAsyncActionFilter
{
	public const string ClientVersionHeaderKey = "X-FB-CLIENT";

	private const int ClientInfoMaxLength = 128;

	async Task IAsyncActionFilter.OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) {
		var clientVersionKey = context.HttpContext.Request.Headers[ClientVersionHeaderKey].FirstOrDefault();
		if (clientVersionKey.IsUseless()) {
			throw new UnspecifiedClientException();
		}

		if (clientVersionKey.Length > ClientInfoMaxLength) {
			throw new UnsupportedClientException(clientVersionKey);
		}

		if (clientsVersions.GetCached(clientVersionKey) is not { } clientVersion) {
			throw new UndefinedClientException(clientVersionKey);
		}

		if (clientVersion.Deprecation.HasValue && clientVersion.Deprecation > clock.Now() && clientVersion.Client.Latest.HasValue()) {
			context.HttpContext.Response.Headers.Append(ClientVersionHeaderKey, $"status=deprecated&exp={clientVersion.Expiration}&link={clientVersion.Client.Latest?.GetLink}");
		}

		if (clientVersion.Expiration.HasValue && clientVersion.Expiration > clock.Now()) {
			throw new ExpiredClientVersionException(clientVersion);
		}

		var path = NullExpressionException.Exec(() => context.HttpContext.Request.Path.Value);
		var versionMatch = VersionPathRegex().Match(path);
		if (versionMatch.Success) {
			int endpointsVersion = int.Parse(versionMatch.Value);

			if (!clientVersion.SupportedEndpointsVersions.Contains(endpointsVersion)) {
				throw new ClientVersionEndpointVersionSupportException(clientVersion, endpointsVersion);
			}
		} else {
			this.LogPathHasNotVersion(path);
		}

		await next();
	}

	[LoggerMessage(LogLevel.Warning, "Unable to detect endpoints version from url {url}")]
	internal partial void LogPathHasNotVersion(string url);

	[GeneratedRegex(@"/v(?<version>\d+)/.*")]
	private static partial Regex VersionPathRegex();
}