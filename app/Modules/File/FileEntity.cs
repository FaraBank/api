using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using NodaTime;

namespace No1.FaraBank.Api.Modules.File;

[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
public class FileEntity : EntityBase
{
	[NormalIndex]
	public virtual Guid VersionGlobalID { get; set; }

	public virtual string? VersionPermanentUrl { get; set; }

	public virtual string? CustomUrl { get; set; }

	public virtual string Bucket { get; set; } = string.Empty;

	[UniqueIndex("Entity")]
	public virtual FilePatternEntity Pattern { get; init; } = null!;

	[UniqueIndex("Entity")]
	public virtual Guid EntityGlobalID { get; init; }

	public virtual string FileName { get; set; } = string.Empty;

	public virtual string Title { get; set; } = string.Empty;

	public virtual string Description { get; set; } = string.Empty;

	public virtual Guid? OwnerGlobalID { get; init; }

	public virtual Guid UploaderID { get; set; } = Guid.Empty;

	public virtual long DownloadsCount { get; set; }

	public virtual Instant? LastDownloaded { get; set; }

	public virtual IList<FileVersionEntity> Versions { get; set; } = [];
}