using Microsoft.OpenApi;
using No1.FaraBank.Api.Modules.Client;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public class SwaggerClientVersionOperationFilter : IOperationFilter
{
	void IOperationFilter.Apply(OpenApiOperation operation, OperationFilterContext context) {
		operation.Parameters ??= [];

		operation.Parameters.Add(new OpenApiParameter {
			Name = ClientVersionCheckFilter.ClientVersionHeaderKey,
			In = ParameterLocation.Header,
			Required = false,
			Schema = new OpenApiSchema {
				Type = JsonSchemaType.String,
				Default = JsonValue.Create("SWAGGER#1"),
			},
		});
	}
}