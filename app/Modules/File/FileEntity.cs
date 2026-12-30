using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data;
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

	[TextLength(Length = FieldLengths.FileVersionPermanentUrl)]
	public virtual string? VersionPermanentUrl { get; set; }

	[TextLength(Length = FieldLengths.FileCustomUrl)]
	public virtual string? CustomUrl { get; set; }

	[TextLength(Length = FieldLengths.FileBucket)]
	public virtual string Bucket { get; set; } = string.Empty;

	[UniqueIndex("Entity")]
	public virtual FilePatternEntity Pattern { get; init; } = null!;

	[UniqueIndex("Entity")]
	public virtual Guid EntityGlobalID { get; init; }

	[TextLength(Length = FieldLengths.FileFileName)]
	public virtual string FileName { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FileTitle)]
	public virtual string Title { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FileDescription)]
	public virtual string Description { get; set; } = string.Empty;

	public virtual Guid? OwnerGlobalID { get; init; }

	public virtual Guid UploaderID { get; set; } = Guid.Empty;

	public virtual long DownloadsCount { get; set; }

	public virtual Instant? LastDownloaded { get; set; }

	public virtual IList<FileVersionEntity> Versions { get; set; } = [];
}