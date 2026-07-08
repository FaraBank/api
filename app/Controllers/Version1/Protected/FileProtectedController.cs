using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files")]
[ApiController]
public class FileProtectedController(IFileContract fileProvider) : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[RequestSizeLimit(1024 * 1024 * 10)]
	[AuthorizationPermission("Protected.File.Upload")]
	public async Task<FileProtectedPortable?> Upload([FromForm] FileUploadProtectedParam input) {
		return await fileProvider.ProtectedUploadAsync(input);
	}
}