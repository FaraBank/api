using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Modules.FilePattern;
using NodaTime;

namespace No1.FaraBank.Api.Modules.File;

public class FileProtectedFilter : EntityFilterBase
{
	public ComparableFilter<Guid>? VersionGlobalID { get; set; }

	public EntityFilter<FilePatternEntity>? Pattern { get; set; }

	public ComparableFilter<Guid>? EntityGlobalID { get; set; }

	public TextFilter? FileName { get; set; }

	public TextFilter? Title { get; set; }

	public TextFilter? Description { get; set; }

	public ComparableFilter<Guid>? OwnerGlobalID { get; set; }

	public ComparableFilter<Guid>? UploaderID { get; set; }

	public ComparableFilter<long>? DownloadsCount { get; set; }

	public ComparableFilter<Instant>? LastDownloaded { get; set; }
}