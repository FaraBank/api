using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Controllers.Version1.Examples;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Filters;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns")]
[ApiController]
public class FilePatternProtectedController(IFilePatternContract patternProvider) : ControllerBase
{
	[HttpPost]
	[AuthorizationPermission("Protected.FilePattern.Write")]
	[SwaggerRequestExample(typeof(FilePatternProtectedParam), typeof(FilePatternPersistExample))]
	public async Task<FilePatternProtectedPortable?> Persist(FilePatternProtectedParam input) {
		return await patternProvider.PersistAsync(input);
	}

	[HttpGet]
	[AuthorizationPermission("Protected.FilePattern.Read")]
	public async Task<Paged<FilePatternProtectedPortable>> Get() {
		return await patternProvider.PagedAsync();
	}
}