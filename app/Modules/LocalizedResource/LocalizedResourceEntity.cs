using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceEntity : EntityBase
{
	[TextLength(Length = FieldLengths.LocalizedResourceEntityClass)]
	public virtual string EntityClass { get; set; } = string.Empty;

	public virtual Guid EntityGlobalID { get; set; } = Guid.Empty;

	[TextLength(Length = FieldLengths.LocalizedResourceKey)]
	public virtual string Key { get; set; } = string.Empty;

	public virtual CultureInfo Culture { get; set; } = null!;

	[TextLength(Length = FieldLengths.LocalizedResourceValue)]
	public virtual string Value { get; set; } = string.Empty;
}