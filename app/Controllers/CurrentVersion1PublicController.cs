using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Shared;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Controllers;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Current")]
[AllowAnonymous]
[ApiController]
[Tags("CurrentVersion1Public")]
public class CurrentVersion1PublicController(ILoggedInUserContract loggedInUserProvider) : ControllerBase
{
	[HttpGet("Profile")]
	[SwaggerOperation(OperationId = "GetCurrentProfile")]
	public LoggedInUser? Profile() {
		return loggedInUserProvider.GetLoggedInUser();
	}
}