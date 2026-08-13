using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.FilePattern;
using Swashbuckle.AspNetCore.Filters;

namespace No1.FaraBank.Api.Controllers.Version1.Examples;

public class FilePatternPersistExample : IExamplesProvider<FilePatternProtectedParam>
{
	public FilePatternProtectedParam GetExamples() {
		return new FilePatternProtectedParam(null, UploadedFileDownloadMode.Proxy, nameof(BankEnterpriseEntity), nameof(BankEnterpriseEntity.Logo), "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic", 1024 * 1000 * 10, string.Empty);
	}
}