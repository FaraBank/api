using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.AcceptanceCriteria;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Data.UserTypes;
using System.Globalization;

namespace No1.FaraBank.Api.Data.Conventions;

public class CultureInfoConvention : IUserTypeConvention
{
	public void Accept(IAcceptanceCriteria<IPropertyInspector> criteria) {
		criteria.Expect(x => x.Property.PropertyType == typeof(CultureInfo));
	}

	public void Apply(IPropertyInstance instance) {
		instance.CustomType<CultureInfoUserType>();
	}
}