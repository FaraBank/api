using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Shared;

namespace No1.FaraBank.Api.Controllers.Public;

[Route("Client")]
[AllowAnonymous]
[ApiController]
public class ClientController(ILoggedInUserContract loggedInUserProvider) : ControllerBase
{
    [HttpGet("Profile")]
    public LoggedInUser? Profile()
    {
        return loggedInUserProvider.GetLoggedInUser();
    }
}