using OpenSearch.Net;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;

namespace No1.FaraBank.Api.Logging;

public class ClientCertificateHttpConnection() : HttpConnection
{
	private const string Path = "/usr/share/opensearch/config/";
	private readonly X509Certificate2 clientCertificate = X509Certificate2.CreateFromPemFile($"{Path}client.pem", $"{Path}client-key.pem");
	private readonly X509Certificate rootCaCertificate = X509CertificateLoader.LoadCertificateFromFile($"{Path}/root-ca.pem");

	protected override HttpMessageHandler CreateHttpClientHandler(RequestData requestData) {
		var handler = new HttpClientHandler {
			AutomaticDecompression = requestData.HttpCompression ? DecompressionMethods.GZip | DecompressionMethods.Deflate : DecompressionMethods.None,
			ClientCertificateOptions = ClientCertificateOption.Manual,
			SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13,
		};

		// Client certificate for mTLS authentication
		handler.ClientCertificates.Add(this.clientCertificate);

		// Proper validation using your Root CA
		handler.ServerCertificateCustomValidationCallback = CertificateValidations.AuthorityIsRoot(this.rootCaCertificate);

		return handler;
	}
}