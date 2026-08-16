using FluentNHibernate.Conventions;
using No1.Commons.Exceptions;
using System.ComponentModel;

namespace No1.FaraBank.Api.Data.Query;

public class TypeFilter : IPropertyFilter
{
	public TypeFilter() {
	}

	public TypeFilter(Type type) {
		TypeValue = type;
	}

	[TypeConverter(typeof(TextTypeConverter))]
	public Type? TypeValue { get; set; }

	public TextFilter? TextValue { get; set; }

	IQueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		List<IQueryPart> queryParts = new();
		if (TypeValue.HasValue()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Equal, NullExpressionException.Valuable(TypeValue.AssemblyQualifiedName)));
		}

		if (TextValue.HasValue() && (TextValue as IPropertyFilter).BuildQuery(propertyName) is { } textQuery) {
			queryParts.Add(textQuery);
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		string queryString = string.Join(" and ", queryParts.Select(x => x.Query));
		object[] values = queryParts.SelectMany(x => x.Values).ToArray();

		return new ParameterizedValuedQuery(queryString, values);
	}
}