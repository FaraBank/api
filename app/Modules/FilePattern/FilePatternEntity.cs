using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Modules.FilePattern;

[Audited]
public class FilePatternEntity : EntityBase
{
	[UniqueIndex]
	public virtual string Key { get; set; } = string.Empty;

	public virtual string EntityType { get; set; } = null!;

	public virtual string PropertyName { get; set; } = string.Empty;

	public virtual string Extensions { get; set; } = string.Empty;

	public virtual long MaxLength { get; set; }

	public virtual string AuthorizationExpression { get; set; } = string.Empty;

	public virtual UploadedFileDownloadMode DownloadMode { get; set; } = UploadedFileDownloadMode.DirectLink;
}