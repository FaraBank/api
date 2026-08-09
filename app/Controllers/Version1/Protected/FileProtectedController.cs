using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files")]
[ApiController]
public class FileProtectedController(IFileProtectedContract fileProvider) : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[AuthorizationPermission(Permissions.ProtectedFileUpload)]
	public async Task<FileProtectedPortable?> Upload([FromForm] FileUploadProtectedParam input) {
		return await fileProvider.ProtectedUploadAsync(input);
	}

	[HttpGet]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<PagedOutput<FileProtectedPortable>> Paged([FromQuery] FileProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await fileProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<FileProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await fileProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}/Contents")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<byte[]> Contents([FromRoute] Guid globalId, CancellationToken cancellationToken = default) => [];

	[HttpGet("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<FileProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await fileProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<FileProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<FileProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByIDs(ids, cancellationToken);
	}
}