namespace No1.FaraBank.Api.Logging;

public record OpenSearchConfig(string ClientCertificateFile, string ClientPrivateKeyFile, string RootCertificateAuthorityFile, string HealthUrl);