using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.FileVersion;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FileVersions")]
[ApiController]
[Tags("FileVersionVersion1Protected")]
public class FileVersionVersion1ProtectedController(IFileVersionProtectedContract versionProvider) : ControllerBase
{
	[HttpGet]
	[SwaggerOperation(OperationId = "ListFileVersions")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<PagedOutput<FileVersionProtectedPortable>> Paged([FromQuery] FileVersionProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await versionProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[SwaggerOperation(OperationId = "GetFileVersionById")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<FileVersionProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await versionProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}")]
	[SwaggerOperation(OperationId = "GetFileVersionByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<FileVersionProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await versionProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[SwaggerOperation(OperationId = "DeleteFileVersionById")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<FileVersionProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[SwaggerOperation(OperationId = "DeleteFileVersionByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<FileVersionProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[SwaggerOperation(OperationId = "DeleteFileVersions")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByIDs(ids, cancellationToken);
	}

	[HttpGet("{globalId:guid}/SignedUrl")]
	[SwaggerOperation(OperationId = "GetFileVersionSignedUrl")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<string> SignedUrl([FromRoute] Guid globalId) {
		return await versionProvider.SignedUrl(globalId);
	}
}