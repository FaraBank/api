using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Utility;
using OpenSearch.Net;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;

namespace No1.FaraBank.Api.Logging;

public class ClientCertificateHttpConnection() : HttpConnection
{
	private static readonly SerilogOpenSearchConnectionConfig Config = ConfigurationUtility.GetNeededConfig<SerilogOpenSearchConnectionConfig>();
	private readonly X509Certificate2 clientCertificate = X509Certificate2.CreateFromPemFile(Config.ClientCertificateFile, Config.ClientPrivateKeyFile);
	private readonly X509Certificate rootCaCertificate = X509CertificateLoader.LoadCertificateFromFile(Config.RootCertificateAuthorityFile);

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