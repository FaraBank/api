using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceEntity : EntityBase
{
	public string EntityClass { get; set; } = string.Empty;

	public Guid EntityGlobalID { get; set; } = Guid.Empty;

	public string Key { get; set; } = string.Empty;

	public CultureInfo Culture { get; set; } = null!;

	public string Value { get; set; } = string.Empty;
}