using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.FileVersion;

namespace No1.FaraBank.Api.Modules.FileVersionProperty;

[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
public class FileVersionPropertyEntity : EntityBase
{
	[NormalIndex]
	[UniqueIndex(nameof(FileVersion) + nameof(Key))]
	public virtual FileVersionEntity FileVersion { get; set; } = null!;

	[UniqueIndex(nameof(FileVersion) + nameof(Key))]
	[TextLength(Length = FieldLengths.FileVersionPropertyKey)]
	public virtual string Key { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FileVersionPropertyValue)]
	public virtual string Value { get; set; } = string.Empty;

	public virtual int Position { get; set; }
}