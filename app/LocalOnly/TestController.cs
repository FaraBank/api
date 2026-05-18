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
public class TestController(ILogger<TestController> logger) : ControllerBase
{
	[HttpGet(nameof(ThrowException))]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Keep")]
	public void ThrowException() => throw new Exception("Exception Message");

	[HttpPost(nameof(InvalidModel))]
	public SampleModel InvalidModel(SampleModel input) => input;

	[HttpPost(nameof(LogTrace))]
	public void LogTrace() => logger.LogTrace("LogTrace is being called");

	[HttpPost(nameof(LogDebug))]
	public void LogDebug() => logger.LogDebug("LogDebug is being called");

	[HttpPost(nameof(LogInformation))]
	public void LogInformation() => logger.LogInformation("LogInformation is being called");

	[HttpPost(nameof(LogWarning))]
	public void LogWarning() => logger.LogWarning("LogWarning is being called");

	[HttpPost(nameof(LogError))]
	public void LogError() => logger.LogError("LogError is being called");

	[HttpPost(nameof(LogCritical))]
	public void LogCritical() => logger.LogCritical("LogCritical is being called");
}