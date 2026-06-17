using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Shared;

namespace No1.FaraBank.Api.Controllers.Version1.Public;

[Route("Current")]
[AllowAnonymous]
[ApiController]
public class CurrentController(ILoggedInUserContract loggedInUserProvider) : ControllerBase
{
	[HttpGet("Profile")]
	public LoggedInUser? Profile() {
		return loggedInUserProvider.GetLoggedInUser();
	}
}