namespace No1.FaraBank.Api.Logging;

public record OpenSearchConnectionConfig(string ClientCertificateFile, string ClientPrivateKeyFile, string RootCertificateAuthorityFile, string HealthUrl);