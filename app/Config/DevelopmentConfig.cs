using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record DevelopmentConfig(bool PrintDetailsPublicly, bool WriteIndented) : IConfig
{
	public static DevelopmentConfig Get(IConfiguration configuration) {
		return configuration.GetSection(nameof(DevelopmentConfig)).Get<DevelopmentConfig>()!;
	}
}