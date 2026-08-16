using Microsoft.OpenApi;
using No1.FaraBank.Api.Models.Core;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace No1.FaraBank.Api.Data.Query;

public sealed class EntitySchemaFilter : ISchemaFilter
{
	private static readonly Type EntityBaseType = typeof(EntityBase);

	public void Apply(IOpenApiSchema schema, SchemaFilterContext context) {
		if (!EntityBaseType.IsAssignableFrom(context.Type)) {
			return;
		}

		if (schema is not OpenApiSchema openApiSchema) {
			return;
		}

		openApiSchema.Type = JsonSchemaType.Integer;
		openApiSchema.Format = "int64";
		openApiSchema.Properties?.Clear();
	}
}