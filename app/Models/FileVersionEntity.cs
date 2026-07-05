using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class FileVersionEntity : EntityBase
{
	[NormalIndex]
	public virtual FileEntity File { get; set; } = null!;

	public virtual string PhysicalPath { get; set; } = null!;

	public virtual string Extension { get; set; } = string.Empty;

	public virtual string MimeType { get; set; } = string.Empty;

	public virtual long BytesCount { get; set; }
}