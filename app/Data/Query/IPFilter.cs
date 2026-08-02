using System.Net;

namespace No1.FaraBank.Api.Data.Query;

public class IPFilter : ExactValue<IPAddress>, IPropertyFilter
{
	public IPFilter() {
	}

	public IPFilter(IPAddress? value, CompareWithValueOperators onProvided = CompareWithValueOperators.Equal, CompareWithoutValueOperators? onEmpty = null) : base(value, onProvided, onEmpty) {
	}

	ParameterizedValuedQuery? IPropertyFilter.BuildQuery(string propertyName) {
		if (QueryPart(propertyName) is not QuerySingleCondition qsc) {
			return null;
		}

		return new ParameterizedValuedQuery(qsc.Query(), qsc.Values);
	}
}