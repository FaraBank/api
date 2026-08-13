using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FileVersionProperty;

namespace No1.FaraBank.Api.Modules.FileVersion;

[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
public class FileVersionEntity : EntityBase
{
	[NormalIndex]
	public virtual FileEntity File { get; set; } = null!;

	public virtual string Extension { get; set; } = string.Empty;

	public virtual string MimeType { get; set; } = string.Empty;

	public virtual long BytesCount { get; set; }

	public virtual string SHA512 { get; set; } = string.Empty;

	public virtual IList<FileVersionPropertyEntity> Properties { get; set; } = [];
}