using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns")]
[ApiController]
public class FilePatternProtectedController(IFilePatternContract patternProvider) : ControllerBase
{
	[HttpPost]
	[AuthorizationPermission("Protected.FilePattern.Write")]
	public async Task<FilePatternProtectedPortable?> Persist(FilePatternProtectedParam input) {
		return await patternProvider.PersistAsync(input);
	}

	[HttpGet]
	[AuthorizationPermission("Protected.FilePattern.Read")]
	public async Task<Paged<FilePatternProtectedPortable>> Get() {
		return await patternProvider.PagedAsync();
	}
}