using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;
using NodaTime;

namespace No1.FaraBank.Api.Models;

public class FileEntity : EntityBase
{
	[NormalIndex]
	public virtual FileVersionEntity? FileVersion { get; set; }

	[UniqueIndex("Entity")]
	public virtual FilePatternEntity Pattern { get; set; } = null!;

	[UniqueIndex("Entity")]
	public virtual Guid EntityGlobalID { get; set; }

	public virtual string FileName { get; set; } = string.Empty;

	public virtual string Title { get; set; } = string.Empty;

	public virtual string Description { get; set; } = string.Empty;

	public virtual bool DirectDownloadAllowed { get; set; }

	public virtual Guid? OwnerGlobalID { get; set; }

	public virtual Guid UploaderID { get; set; } = Guid.Empty;

	public virtual long DownloadsCount { get; set; }

	public virtual Instant? LastDownloaded { get; set; }

	public virtual IList<FilePropertyEntity> Properties { get; set; } = [];
}