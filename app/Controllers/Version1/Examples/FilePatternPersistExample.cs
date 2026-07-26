using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using Swashbuckle.AspNetCore.Filters;

namespace No1.FaraBank.Api.Controllers.Version1.Examples;

public class FilePatternPersistExample : IExamplesProvider<FilePatternProtectedParam>
{
	public FilePatternProtectedParam GetExamples() {
		return new FilePatternProtectedParam(null, UploadedFileDownloadMode.Endpoint, nameof(BankEnterpriseEntity), nameof(BankEnterpriseEntity.Logo), "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic", string.Empty);
	}
}