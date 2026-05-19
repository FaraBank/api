namespace No1.FaraBank.Api.Config;

public record SerilogExtendecConfig(SerilogOpenSearchSinkConfig OpenSearchSinkConfig)
{
	public static SerilogExtendecConfig Get(IConfiguration configuration) => configuration.GetSection(nameof(SerilogExtendecConfig)).Get<SerilogExtendecConfig>()!;
}