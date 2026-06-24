using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.Attributes;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class UniqueConvention : IPropertyConvention
{
	public void Apply(IPropertyInstance instance) {
		var uniqueAttribute = instance.Property.MemberInfo.GetCustomAttribute<UniqueColumnAttribute>();
		if (uniqueAttribute.HasValue()) {
			if (uniqueAttribute.IndexName.IsUsable()) {
				instance.UniqueKey(uniqueAttribute.IndexName);
			} else {
				instance.Unique();
			}
		}
	}
}