using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Conventions;

public class NullabilityConvention : IPropertyConvention, IReferenceConvention
{
	private static readonly NullabilityInfoContext NullabilityContext = new();

	public static bool IsNullable(PropertyInfo property) {
		var info = NullabilityContext.Create(property);

		return info.WriteState == NullabilityState.Nullable;
	}

	void IConvention<IPropertyInspector, IPropertyInstance>.Apply(IPropertyInstance instance) {
		var property = (PropertyInfo)instance.Property.MemberInfo;
		var nullable = NullabilityContext.Create(property).WriteState == NullabilityState.Nullable;

		if (!nullable) {
			instance.Not.Nullable();
		}
	}

	void IConvention<IManyToOneInspector, IManyToOneInstance>.Apply(IManyToOneInstance instance) {
		var property = (PropertyInfo)instance.Property.MemberInfo;
		var nullable = NullabilityContext.Create(property).WriteState == NullabilityState.Nullable;

		if (!nullable) {
			instance.Not.Nullable();
		}
	}
}