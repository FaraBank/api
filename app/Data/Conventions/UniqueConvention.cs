using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.Attributes;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class UniqueConvention : IPropertyConvention, IReferenceConvention
{
	void IConvention<IPropertyInspector, IPropertyInstance>.Apply(IPropertyInstance instance) {
		UniqueIndexAttribute? uniqueAttribute = instance.Property.MemberInfo.GetCustomAttribute<UniqueIndexAttribute>();
		if (!uniqueAttribute.HasValue()) {
			return;
		}

		if (uniqueAttribute.Names.IsUsable()) {
			instance.UniqueKey(uniqueAttribute.Names);
		} else {
			instance.Unique();
		}
	}

	void IConvention<IManyToOneInspector, IManyToOneInstance>.Apply(IManyToOneInstance instance) {
		UniqueIndexAttribute? uniqueAttribute = instance.Property.MemberInfo.GetCustomAttribute<UniqueIndexAttribute>();
		if (!uniqueAttribute.HasValue()) {
			return;
		}

		if (uniqueAttribute.Names.IsUsable()) {
			instance.UniqueKey(uniqueAttribute.Names);
		} else {
			instance.Unique();
		}
	}
}