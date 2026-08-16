using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.FileVersion.Version1;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FileVersions")]
[ApiController]
public class FileVersionProtectedController(IFileVersionProtectedContract versionProvider) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<PagedOutput<FileVersionProtectedPortable>> Paged([FromQuery] FileVersionProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await versionProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<FileVersionProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await versionProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<FileVersionProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await versionProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<FileVersionProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<FileVersionProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[AuthorizationPermission(Permissions.ProtectedFileVersionWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await versionProvider.DeleteByIDs(ids, cancellationToken);
	}

	[HttpGet("{globalId:guid}/SignedUrl")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<string> SignedUrl([FromRoute] Guid globalId) {
		return await versionProvider.SignedUrl(globalId);
	}
}