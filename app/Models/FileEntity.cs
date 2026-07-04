using No1.FaraBank.Api.Models.Core;
using NodaTime;

namespace No1.FaraBank.Api.Models;

public class FileEntity : EntityBase
{
	public virtual Type EntityType { get; set; } = null!;

	public virtual long EntityID { get; set; }

	public virtual string EntityProperty { get; set; } = string.Empty;

	public virtual string FileName { get; set; } = string.Empty;

	public virtual string Title { get; set; } = string.Empty;

	public virtual string Description { get; set; } = string.Empty;

	public virtual string Extension { get; set; } = string.Empty;

	public virtual long BytesCount { get; set; }

	public virtual string MimeType { get; set; } = string.Empty;

	public virtual string PhysicalPath { get; set; } = string.Empty;

	public virtual string VirtualPath { get; set; } = string.Empty;

	public virtual bool DirectDownloadAllowed { get; set; }

	public virtual Guid? OwnerID { get; set; }

	public virtual Guid UploaderID { get; set; } = Guid.Empty;

	public virtual string? AuthorizationExpression { get; set; }

	public virtual long DownloadsCount { get; set; }

	public virtual Instant LastDownloaded { get; set; }

	public virtual List<FilePropertyEntity> Properties { get; set; } = [];
}