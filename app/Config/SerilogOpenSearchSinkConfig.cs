namespace No1.FaraBank.Api.Config;

public record SerilogOpenSearchSinkConfig(
	string NodeUris,
	string IndexFormat,
	string Username,
	string Password,
	string EmitEventFailure,
	string AutoRegisterTemplate,
	string ModifyConnectionSettings,
	string ConnectionConfigurationServerCertificateValidationCallback,
	string ConnectionConfigurationSkipCertificateValidation,
	string ConnectionConfigurationThrowExceptions,
	string ServerCertificateFingerprint
);