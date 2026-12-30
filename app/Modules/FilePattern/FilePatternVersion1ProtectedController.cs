using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace No1.FaraBank.Api.Modules.FilePattern;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FilePatterns")]
[ApiController]
[Tags("FilePatternVersion1Protected")]
public class FilePatternVersion1ProtectedController(IFilePatternProtectedContract patternProvider) : ControllerBase
{
	[HttpGet]
	[SwaggerOperation(OperationId = "ListFilePatterns")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternRead)]
	public async Task<PagedOutput<FilePatternProtectedPortable>> Paged([FromQuery] FilePatternProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await patternProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[SwaggerOperation(OperationId = "GetFilePatternById")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternRead)]
	public async Task<FilePatternProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await patternProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}")]
	[SwaggerOperation(OperationId = "GetFilePatternByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternRead)]
	public async Task<FilePatternProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await patternProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpPost]
	[SwaggerOperation(OperationId = "PersistFilePattern")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternWrite)]
	[SwaggerRequestExample(typeof(FilePatternProtectedParam), typeof(FilePatternPersistExample))]
	public async Task<FilePatternProtectedPortable?> Persist(FilePatternProtectedParam input) {
		return await patternProvider.PersistAsync(input);
	}

	[HttpDelete("{id:long}")]
	[SwaggerOperation(OperationId = "DeleteFilePatternById")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternWrite)]
	public async Task<FilePatternProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await patternProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[SwaggerOperation(OperationId = "DeleteFilePatternByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternWrite)]
	public async Task<FilePatternProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await patternProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[SwaggerOperation(OperationId = "DeleteFilePatterns")]
	[AuthorizationPermission(Permissions.ProtectedFilePatternWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await patternProvider.DeleteByIDs(ids, cancellationToken);
	}
}