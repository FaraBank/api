using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using No1.EnvBasedEndpoints;
using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.LocalOnly;

[Route("LocalOnly/Test")]
[ApiController]
[NonProduction]
[AllowAnonymous]
public class TestController : ControllerBase
{
	[HttpGet(nameof(ThrowException))]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Keep")]
	public void ThrowException() => throw new Exception("Exception Message");

	[HttpPost(nameof(InvalidModel))]
	public SampleModel InvalidModel(SampleModel input) => input;

	[HttpPost(nameof(InvalidQuery))]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Keep")]
	public void InvalidQuery() => throw new Exception("Exception Message");
}