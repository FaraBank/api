using FluentNHibernate;
using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Repos.Conventions;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class IndexConvention : IPropertyConvention, IReferenceConvention
{
	public static string IndexName(Member member) {
		return TableNameConvention.TableName(NullExpressionException.Exec(() => member.MemberInfo.ReflectedType)) + "__" + member.Name.SnakeCase();
	}

	void IConvention<IPropertyInspector, IPropertyInstance>.Apply(IPropertyInstance instance) {
		if (instance.Property.MemberInfo.GetCustomAttribute<NormalIndexAttribute>() is { } indexAttribute) {
			instance.Index(indexAttribute.Indexes.Otherwise(IndexName(instance.Property)));
		}
	}

	void IConvention<IManyToOneInspector, IManyToOneInstance>.Apply(IManyToOneInstance instance) {
		if (instance.Property.MemberInfo.GetCustomAttribute<NormalIndexAttribute>() is { } indexAttribute) {
			instance.Index(indexAttribute.Indexes.Otherwise(IndexName(instance.Property)));
		}
	}
}