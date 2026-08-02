using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace No1.FaraBank.Api.Data.Query;

public class DebugDocumentFilter : IDocumentFilter
{
	public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context) {
		Console.WriteLine($"doc.Paths: {swaggerDoc.Paths}");
	}
}