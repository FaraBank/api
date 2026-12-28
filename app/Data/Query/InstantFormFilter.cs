using Microsoft.OpenApi;
using NodaTime;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace No1.FaraBank.Api.Data.Query;

/// <summary>
///     Documents <see cref="Instant"/> form fields as date-time texts.
///     Swashbuckle merges fields of object types into the form without their names, which makes the document invalid.
/// </summary>
public class InstantFormFilter : IRequestBodyFilter
{
	public void Apply(IOpenApiRequestBody requestBody, RequestBodyFilterContext context) {
		string[] names = [
			.. (context.FormParameterDescriptions ?? [])
				.Where(parameter => parameter.ModelMetadata?.UnderlyingOrModelType == typeof(Instant))
				.Select(parameter => parameter.Name),
		];

		if (names.Length == 0 || requestBody.Content is null) {
			return;
		}

		foreach (OpenApiMediaType content in requestBody.Content.Values.OfType<OpenApiMediaType>()) {
			if (content.Schema is not OpenApiSchema schema) {
				continue;
			}

			schema.AllOf = schema.AllOf?.Where(part => part is not OpenApiSchemaReference { Reference.Id: nameof(Instant) }).ToList();
			OpenApiSchema form = schema.AllOf is [OpenApiSchema single] ? single : schema;
			form.Type = JsonSchemaType.Object;
			form.Properties ??= new Dictionary<string, IOpenApiSchema>();
			content.Encoding ??= new Dictionary<string, OpenApiEncoding>();
			foreach (string name in names) {
				form.Properties[name] = new OpenApiSchema {
					Type = JsonSchemaType.String,
					Format = "date-time",
				};
				content.Encoding[name] = new OpenApiEncoding { Style = ParameterStyle.Form };
			}

			content.Schema = form;
		}
	}
}