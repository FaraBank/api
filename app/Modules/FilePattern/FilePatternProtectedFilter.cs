using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Enums;

namespace No1.FaraBank.Api.Modules.FilePattern;

public class FilePatternProtectedFilter : EntityFilterBase
{
	public virtual TextFilter? Key { get; set; }

	public virtual TypeFilter? Type { get; set; }

	public virtual TextFilter? PropertyName { get; set; }

	public virtual TextFilter? Extensions { get; set; }

	public virtual ComparableFilter<long>? MaxLength { get; set; }

	public virtual TextFilter? AuthorizationExpression { get; set; }

	public virtual EnumFilter<UploadedFileDownloadMode>? DownloadMode { get; set; }
}