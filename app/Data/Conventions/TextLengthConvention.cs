using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.Attributes;

namespace No1.FaraBank.Api.Data.Conventions;

public class TextLengthConvention : AttributePropertyConvention<TextLengthAttribute>
{
	protected override void Apply(TextLengthAttribute attribute, IPropertyInstance instance) {
		instance.Length(attribute.Length);
	}
}