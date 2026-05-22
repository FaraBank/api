using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.LocalOnly;

[Route("LocalOnly/Test")]
[ApiController]
[NonProduction]
[AllowAnonymous]
public partial class TestController(ILogger<TestController> logger, IClockContract clock) : ControllerBase
{
	[HttpGet(nameof(ThrowException))]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Keep")]
	public void ThrowException() => throw new Exception("Exception Message");

	[HttpPost(nameof(InvalidModel))]
	public SampleModel InvalidModel(SampleModel input) => input;

	[HttpGet(nameof(LogTrace))]
	public void LogTrace() => TestLogTemplates.LogTrace(logger, clock.Now());

	[HttpGet(nameof(LogDebug))]
	public void LogDebug() => TestLogTemplates.LogDebug(logger, clock.Now());

	[HttpGet(nameof(LogInformation))]
	public void LogInformation() => TestLogTemplates.LogInformation(logger, clock.Now());

	[HttpGet(nameof(LogWarning))]
	public void LogWarning() => TestLogTemplates.LogWarning(logger, clock.Now());

	[HttpGet(nameof(LogError))]
	public void LogError() => TestLogTemplates.LogError(logger, clock.Now());

	[HttpGet(nameof(LogCritical))]
	public void LogCritical() => TestLogTemplates.LogCritical(logger, clock.Now());
}