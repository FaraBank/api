using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.Attributes;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class UniqueConvention : IPropertyConvention, IReferenceConvention
{
	void IConvention<IManyToOneInspector, IManyToOneInstance>.Apply(IManyToOneInstance instance) {
		var uniqueAttribute = instance.Property.MemberInfo.GetCustomAttribute<UniqueKeysAttribute>();
		if (uniqueAttribute.HasValue()) {
			if (uniqueAttribute.IndexName.IsUsable()) {
				instance.UniqueKey(uniqueAttribute.IndexName);
			} else {
				instance.Unique();
			}
		}
	}

	void IConvention<IPropertyInspector, IPropertyInstance>.Apply(IPropertyInstance instance) {
		var uniqueAttribute = instance.Property.MemberInfo.GetCustomAttribute<UniqueKeysAttribute>();
		if (uniqueAttribute.HasValue()) {
			if (uniqueAttribute.IndexName.IsUsable()) {
				instance.UniqueKey(uniqueAttribute.IndexName);
			} else {
				instance.Unique();
			}
		}
	}
}