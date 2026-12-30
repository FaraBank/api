using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.File;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Files")]
[ApiController]
[Tags("FileVersion1Public")]
public class FileVersion1PublicController(IFilePublicContract fileProvider) : ControllerBase
{
	[HttpPost]
	[SwaggerOperation(OperationId = "UploadFile")]
	[Consumes("multipart/form-data")]
	[AuthorizationPermission(Permissions.PublicFileUpload)]
	[AuthorizationExpression("input.OwnerGlobalID == null")]
	public async Task<FilePublicPortable?> Persist([ScopedParameterExpression(nameof(FileUploadPublicParams.OwnerGlobalID), "User.GlobalID")][FromForm] FileUploadPublicParams input) {
		return await fileProvider.PublicUploadAsync(input);
	}

	[AllowAnonymous]
	[HttpGet("{globalId:guid}")]
	[SwaggerOperation(OperationId = "StreamFile")]
	public async Task<IActionResult?> Stream([FromRoute] Guid globalId) {
		StreamFileOutput result = await fileProvider.Stream(globalId);
		return File(result.FileStream, result.ContentType, null, result.LastModified, result.EntityTag, result.EnableRangeProcessing);
	}
}