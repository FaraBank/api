using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace No1.FaraBank.Api.Data.Query;

public sealed class TypeSchemaFilter : ISchemaFilter
{
	public void Apply(IOpenApiSchema schema, SchemaFilterContext context) {
		if (context.Type != typeof(Type)) {
			return;
		}

		if (schema is OpenApiSchema openApiSchema) {
			openApiSchema.Type = JsonSchemaType.String;
			openApiSchema.Format = null;
			openApiSchema.Properties?.Clear();
		}
	}
}