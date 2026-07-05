using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record FileStortageConfig(string DirectDownloadFilesPhysicalLocation, string SecuredDownloadFilesPhysicalLocation, int MaximumSmallFileSize = 100 * 1024) : IConfig
{
	public static FileStortageConfig Get(IConfiguration configuration) {
		return configuration.GetSection(nameof(FileStortageConfig)).Get<FileStortageConfig>()!;
	}
}