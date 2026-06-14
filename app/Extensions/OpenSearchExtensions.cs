using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Logging;
using OpenSearch.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace No1.FaraBank.Api.Extensions;

public static class OpenSearchExtensions
{
	internal const string OpenSearchKey = nameof(OpenSearchKey);

	public static void RegisterOpenSearchCertificateSignedHttpClient(this WebApplicationBuilder builder) {
		var osConfig = builder.Configuration.GetOptionalConfig<OpenSearchConfig>();
		if (osConfig.HasValue() && osConfig.HealthUrl.IsUsable()) {
			builder.Services.AddHttpClient(
				OpenSearchKey,
				client => client.BaseAddress = new Uri(osConfig.HealthUrl)
			).ConfigurePrimaryHttpMessageHandler(() => Handler(osConfig));
		}
	}

	private static HttpClientHandler Handler(OpenSearchConfig osConfig) {
		var handler = new HttpClientHandler {
			ClientCertificateOptions = ClientCertificateOption.Manual,
			SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
		};

		// Load client cert (PEM/key) and add to handler
		var clientCert = X509Certificate2.CreateFromPemFile(osConfig.ClientCertificateFile, osConfig.ClientPrivateKeyFile);
		handler.ClientCertificates.Add(clientCert);

		// Load root CA and use validation callback that checks authority
		var rootCa = X509CertificateLoader.LoadCertificateFromFile(osConfig.RootCertificateAuthorityFile);
		handler.ServerCertificateCustomValidationCallback = CertificateValidations.AuthorityIsRoot(rootCa);

		return handler;
	}
}