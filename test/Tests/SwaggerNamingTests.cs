using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using No1.FaraBank.Api;
using No1.FaraBank.Api.Controllers.Core;
using Swashbuckle.AspNetCore.Annotations;
using System.Reflection;

namespace test.Tests;

// API clients are generated from tags and operation ids, so both must be explicit.
public class SwaggerNamingTests
{
	private static readonly Type[] Controllers = [.. typeof(Program).Assembly.GetTypes().Where(type => !type.IsAbstract && type.IsSubclassOf(typeof(ControllerBase))),];

	[Fact]
	public void WhenControllerIsDefinedThenItHasExplicitTag() {
		Assert.NotEmpty(Controllers);
		Assert.All(Controllers, controller => Assert.Single(controller.GetCustomAttribute<TagsAttribute>()?.Tags ?? []));
	}

	[Fact]
	public void WhenEndpointIsDefinedThenItHasExplicitOperationId() {
		Assert.All(Controllers.SelectMany(Endpoints), endpoint => Assert.False(string.IsNullOrWhiteSpace(OperationId(endpoint)), $"{endpoint.DeclaringType!.Name}.{endpoint.Name} has no operation id."));
	}

	[Fact]
	public void WhenEndpointsShareDocumentThenOperationIdsAreUnique() {
		IEnumerable<string> duplicates = Controllers
			.GroupBy(controller => VersionedAudiencedEndpoint.Versions.FirstOrDefault(version => version.Matches(controller.Name))?.Name)
			.SelectMany(document => document.SelectMany(Endpoints).GroupBy(OperationId).Where(group => group.Count() > 1).Select(group => $"{document.Key}: {group.Key}"));

		Assert.Empty(duplicates);
	}

	private static IEnumerable<MethodInfo> Endpoints(Type controller) {
		return controller.GetMethods().Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any());
	}

	private static string? OperationId(MethodInfo endpoint) {
		return endpoint.GetCustomAttribute<SwaggerOperationAttribute>()?.OperationId;
	}
}