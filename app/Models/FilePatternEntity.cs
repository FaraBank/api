using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models.Core;
using System.ComponentModel;

namespace No1.FaraBank.Api.Models;

[TypeConverter(typeof(EntityTypeConverter))]
public partial class FilePatternEntity : EntityBase
{
	[UniqueIndexAttribute]
	public virtual string Key { get; set; } = string.Empty;

	public virtual Type EntityType { get; set; } = null!;

	public virtual string PropertName { get; set; } = string.Empty;

	public virtual string Extensions { get; set; } = string.Empty;

	public virtual long MaxLength { get; set; }

	public virtual string AuthorizationExpression { get; set; } = string.Empty;

	public virtual UploadedFileDownloadMode DownloadMode { get; set; } = UploadedFileDownloadMode.DirectLink;
}