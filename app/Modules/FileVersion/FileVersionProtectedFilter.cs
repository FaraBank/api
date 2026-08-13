using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionProtectedFilter : EntityFilterBase
{
	public virtual EntityFilter<FileEntity>? File { get; set; }

	public virtual TextFilter? Extension { get; set; }

	public virtual TextFilter? MimeType { get; set; }

	public virtual ComparableFilter<long>? BytesCount { get; set; }

	public virtual TextFilter? SHA512 { get; set; }
}