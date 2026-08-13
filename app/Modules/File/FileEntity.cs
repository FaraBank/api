using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using NodaTime;

namespace No1.FaraBank.Api.Modules.File;

[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
public class FileEntity : EntityBase
{
	[NormalIndex]
	public virtual Guid VersionGlobalID { get; set; }

	[TextLengthAttribute(Length = 1024)]
	public virtual string? VersionPermanentUrl { get; set; }

	[UniqueIndex("Entity")]
	public virtual FilePatternEntity Pattern { get; set; } = null!;

	[UniqueIndex("Entity")]
	public virtual Guid EntityGlobalID { get; set; }

	public virtual string FileName { get; set; } = string.Empty;

	public virtual string Title { get; set; } = string.Empty;

	public virtual string Description { get; set; } = string.Empty;

	public virtual Guid? OwnerGlobalID { get; set; }

	public virtual Guid UploaderID { get; set; } = Guid.Empty;

	public virtual long DownloadsCount { get; set; }

	public virtual Instant? LastDownloaded { get; set; }

	public virtual IList<FileVersionEntity> Versions { get; set; } = [];
}