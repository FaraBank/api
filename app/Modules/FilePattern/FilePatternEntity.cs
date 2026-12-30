using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Enums;

namespace No1.FaraBank.Api.Modules.FilePattern;

public class FilePatternEntity : EntityBase
{
	[UniqueIndex]
	[TextLength(Length = FieldLengths.FilePatternKey)]
	public virtual string Key { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FilePatternEntityType)]
	public virtual string EntityType { get; set; } = null!;

	[TextLength(Length = FieldLengths.FilePatternPropertyName)]
	public virtual string PropertyName { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FilePatternExtensions)]
	public virtual string Extensions { get; set; } = string.Empty;

	public virtual long MaxLength { get; set; }

	[TextLength(Length = FieldLengths.FilePatternAuthorizationExpression)]
	public virtual string AuthorizationExpression { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.FilePatternDownloadMode)]
	public virtual UploadedFileDownloadMode DownloadMode { get; set; } = UploadedFileDownloadMode.Direct;
}