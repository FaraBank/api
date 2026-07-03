using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.Attributes;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class IndexConvention : IPropertyConvention, IReferenceConvention
{
	void IConvention<IManyToOneInspector, IManyToOneInstance>.Apply(IManyToOneInstance instance) {
		if (instance.Property.MemberInfo.GetCustomAttribute<IndexesAttribute>() is { } indexAttribute) {
			instance.Index(indexAttribute.Indexes);
		}
	}

	void IConvention<IPropertyInspector, IPropertyInstance>.Apply(IPropertyInstance instance) {
		if (instance.Property.MemberInfo.GetCustomAttribute<IndexesAttribute>() is { } indexAttribute) {
			instance.Index(indexAttribute.Indexes);
		}
	}
}