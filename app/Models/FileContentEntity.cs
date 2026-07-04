using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class FileContentEntity : EntityBase
{
	[Indexes]
	public virtual FileEntity File { get; set; } = null!;
}