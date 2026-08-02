using System.ComponentModel;

namespace No1.FaraBank.Api.Data.Query;

public class TypeFilter : IPropertyFilter
{
	public TypeFilter() {
	}

	public TypeFilter(Type type) {
		this.TypeValue = type;
	}

	[TypeConverter(typeof(TextTypeConverter))]
	public Type? TypeValue { get; set; }

	public TextFilter? TextValue { get; set; }

	public static TypeFilter By<T>() {
		return new TypeFilter(typeof(T));
	}

	ParameterizedValuedQuery? IPropertyFilter.BuildQuery(string propertyName) {
		throw new NotImplementedException();
	}
}