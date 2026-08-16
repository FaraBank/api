using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;

namespace No1.FaraBank.Api.Modules.File.Version1.Public;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Files")]
[ApiController]
public class FilePublicController(IFilePublicContract fileProvider) : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[AuthorizationPermission(Permissions.PublicFileUpload)]
	[AuthorizationExpression("input.OwnerGlobalID == null")]
	public async Task<FilePublicPortable?> Persist([ScopedParameterExpression(nameof(FileUploadPublicParams.OwnerGlobalID), "User.GlobalID")][FromForm] FileUploadPublicParams input) {
		return await fileProvider.PublicUploadAsync(input);
	}

	[AllowAnonymous]
	[HttpGet("{globalId:guid}")]
	public async Task<IActionResult?> Stream([FromRoute] Guid globalId) {
		StreamFileOutput result = await fileProvider.Stream(globalId);
		return File(result.FileStream, result.ContentType, null, result.LastModified, result.EntityTag, result.EnableRangeProcessing);
	}
}