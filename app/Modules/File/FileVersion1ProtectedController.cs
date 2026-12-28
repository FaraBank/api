using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.File;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files")]
[ApiController]
[Tags("FileVersion1Protected")]
public class FileVersion1ProtectedController(IFileProtectedContract fileProvider) : ControllerBase
{
	[HttpPost]
	[SwaggerOperation(OperationId = "UploadFile")]
	[Consumes("multipart/form-data")]
	[AuthorizationPermission(Permissions.ProtectedFileUpload)]
	public async Task<FileProtectedPortable?> Upload([FromForm] FileUploadProtectedParam input) {
		return await fileProvider.ProtectedUploadAsync(input);
	}

	[HttpGet]
	[SwaggerOperation(OperationId = "ListFiles")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<PagedOutput<FileProtectedPortable>> Paged([FromQuery] FileProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await fileProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[SwaggerOperation(OperationId = "GetFileById")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<FileProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await fileProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}/Contents")]
	[SwaggerOperation(OperationId = "GetFileContents")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<byte[]> Contents([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return [];
	}

	[HttpGet("{globalId:guid}")]
	[SwaggerOperation(OperationId = "GetFileByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFileRead)]
	public async Task<FileProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await fileProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[SwaggerOperation(OperationId = "DeleteFileById")]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<FileProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[SwaggerOperation(OperationId = "DeleteFileByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<FileProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[SwaggerOperation(OperationId = "DeleteFiles")]
	[AuthorizationPermission(Permissions.ProtectedFileWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await fileProvider.DeleteByIDsAsync(ids, cancellationToken);
	}
}