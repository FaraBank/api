using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FileVersionProperty;

namespace No1.FaraBank.Api.Modules.FileVersion;

[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
public class FileVersionEntity : EntityBase
{
	[NormalIndex]
	public virtual FileEntity File { get; init; } = null!;

	[TextLength(Length = FieldLengths.FileVersionExtension)]
	public virtual string Extension { get; init; } = string.Empty;

	[TextLength(Length = FieldLengths.FileVersionMimeType)]
	public virtual string MimeType { get; init; } = string.Empty;

	public virtual long BytesCount { get; init; }

	[TextLength(Length = FieldLengths.FileVersionSHA512)]
	public virtual string SHA512 { get; set; } = string.Empty;

	public virtual IList<FileVersionPropertyEntity> Properties { get; set; } = [];
}