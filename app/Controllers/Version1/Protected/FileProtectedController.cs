using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Portables.Protected;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/Files")]
[ApiController]
public class FileProtectedController : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[RequestSizeLimit(1024 * 1024 * 10)]
	[Authorize(Policy = "File.Write")]
	public FileManagerPortable Persist(FileManagerInput input, string entityName, Guid entityId) {
		throw new NotImplementedException();
	}
}