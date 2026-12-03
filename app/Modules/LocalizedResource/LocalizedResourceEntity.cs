using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceEntity : EntityBase
{
	public virtual string EntityClass { get; set; } = string.Empty;

	public virtual Guid EntityGlobalID { get; set; } = Guid.Empty;

	public virtual string Key { get; set; } = string.Empty;

	public virtual CultureInfo Culture { get; set; } = null!;

	public virtual string Value { get; set; } = string.Empty;
}