using Microsoft.OpenApi;
using NodaTime;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace No1.FaraBank.Api.Data.Query;

public class InstantParameterFilter : IParameterFilter
{
	public void Apply(IOpenApiParameter parameter, ParameterFilterContext context) {
		var type = context.PropertyInfo?.PropertyType
			?? context.ParameterInfo?.ParameterType;

		if (type != typeof(Instant) && type != typeof(Instant?)) {
			return;
		}

		if (parameter is not OpenApiParameter concrete) {
			return;
		}

		concrete.Schema = new OpenApiSchema {
			Type = JsonSchemaType.String,
			Format = "date-time",
		};
	}
}