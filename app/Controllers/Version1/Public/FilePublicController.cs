using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;

namespace No1.FaraBank.Api.Controllers.Version1.Public;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Files")]
[ApiController]
public class FilePublicController(IFileContract fileProvider) : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[RequestSizeLimit(1024 * 1024 * 10)]
	[AuthorizationPermission("Public.File.Write")]
	[AuthorizationExpression("input.OwnerGlobalID == null")]
	public async Task<FilePublicPortable?> Persist([ScopedParameterExpression(nameof(FileUploadPublicParams.OwnerGlobalID), "User.GlobalID")][FromForm] FileUploadPublicParams input) {
		return await fileProvider.PublicUploadAsync(input);
	}
}