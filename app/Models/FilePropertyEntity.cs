using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class FilePropertyEntity : EntityBase
{
	[Indexes(Indexes = nameof(File))]
	[UniqueKeys(nameof(File) + nameof(Key))]
	public virtual FileEntity File { get; set; } = null!;

	[UniqueKeys(nameof(File) + nameof(Key))]
	public virtual string Key { get; set; } = string.Empty;

	public virtual string Value { get; set; } = string.Empty;

	public virtual int Position { get; set; }
}