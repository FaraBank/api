using System.Net;

namespace No1.FaraBank.Api.Data.Query;

public class IpFilter : IPropertyFilter
{
	public IPAddress? IP { get; set; }

	ParameterizedValuedQuery? IPropertyFilter.BuildQuery(string propertyName) {
		throw new NotImplementedException();
	}
}