using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace No1.FaraBank.Api.LocalOnly;

[Route("LocalOnly/Test")]
[ApiController]
[Environment([], [nameof(Environments.Production)])]
[AllowAnonymous]
public class TestController : ControllerBase
{
	[HttpGet]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Remains")]
	public void ThrowException() => throw new Exception("Exception Message");
}