namespace No1.FaraBank.Api.Controllers.Version1.Examples;

using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using No1.Commons.Exceptions;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

public sealed class MultipleExamplesOperationFilter(IServiceProvider serviceProvider) : IOperationFilter
{
	private readonly IServiceProvider serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

	public void Apply(OpenApiOperation operation, OperationFilterContext context) {
		if (operation == null || context == null) {
			return;
		}

		if (context.ApiDescription.ActionDescriptor is not ControllerActionDescriptor controllerActionDescriptor) {
			return;
		}

		MethodInfo methodInfo = controllerActionDescriptor.MethodInfo;

		AddRequestExamples(operation, methodInfo);
		AddResponseExamples(operation, methodInfo);
	}

	private static JsonNode ConvertExample(object example) {
		return JsonNode.Parse(JsonSerializer.Serialize(example)) ?? throw new InvalidOperationException("Cannot convert example to JsonNode.");
	}

	private void AddRequestExamples(OpenApiOperation operation, MethodInfo methodInfo) {
		Type[] providerTypes = [.. methodInfo.GetCustomAttributes<SwaggerRequestExampleAttribute>().Select(attribute => attribute.ExamplesProviderType)];

		if (providerTypes.Length == 0) {
			return;
		}

		IDictionary<string, OpenApiMediaType>? requestContent = operation.RequestBody?.Content;

		if (requestContent == null) {
			return;
		}

		foreach (OpenApiMediaType content in requestContent.Values) {
			if (content == null) {
				continue;
			}

			content.Examples ??= new Dictionary<string, IOpenApiExample>();

			foreach (Type providerType in providerTypes) {
				object? example = CreateExample(providerType);

				if (example == null) {
					continue;
				}

				content.Examples[providerType.Name] = new OpenApiExample {
					Summary = providerType.Name,
					Value = ConvertExample(example),
				};
			}
		}
	}

	private void AddResponseExamples(OpenApiOperation operation, MethodInfo methodInfo) {
		Type[] providerTypes = [.. methodInfo.GetCustomAttributes<SwaggerResponseExampleAttribute>().Select(attribute => attribute.ExamplesProviderType)];

		if (providerTypes.Length == 0) {
			return;
		}

		foreach (SwaggerResponseExampleAttribute attribute in methodInfo.GetCustomAttributes<SwaggerResponseExampleAttribute>()) {
			if (!operation.Responses!.TryGetValue(attribute.StatusCode.ToString(), out IOpenApiResponse? response)) {
				continue;
			}

			if (response is not OpenApiResponse openApiResponse) {
				continue;
			}

			IDictionary<string, OpenApiMediaType>? responseContent = openApiResponse.Content;

			if (responseContent == null) {
				continue;
			}

			foreach (OpenApiMediaType content in responseContent.Values) {
				if (content == null) {
					continue;
				}

				content.Examples ??= new Dictionary<string, IOpenApiExample>();

				foreach (Type providerType in providerTypes) {
					object? example = CreateExample(providerType);

					if (example == null) {
						continue;
					}

					content.Examples[providerType.Name] = new OpenApiExample {
						Summary = providerType.Name,
						Value = ConvertExample(example),
					};
				}
			}
		}
	}

	private object? CreateExample(Type providerType) {
		object provider = serviceProvider.GetService(providerType) ?? throw new InvalidOperationException($"Example provider '{providerType.FullName}' is not registered.");
		var exampleType = NullExpressionException.Exec(() => provider.GetType().GetInterfaces()
			.Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IExamplesProvider<>))
			.Select(i => i.GetGenericArguments()[0]).FirstOrDefault());
		const string getExamples = nameof(IExamplesProvider<>.GetExamples);
		var method = typeof(IExamplesProvider<>).MakeGenericType(exampleType).GetMethod(getExamples);

		return method == null
			? throw new InvalidOperationException($"Example provider '{providerType.FullName}' does not contain {getExamples}().")
			: method.Invoke(provider, null);
	}
}