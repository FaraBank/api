using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.Commons.Exceptions;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;
using NodaTime;
using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.LocalOnly;

[Route("LocalOnly/Test")]
[ApiController]
[NonProduction]
public partial class TestController(ILogger<TestController> logger, IClockContract clock) : ControllerBase
{
	[AllowAnonymous]
	[HttpGet(nameof(ThrowException))]
	[SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Keep")]
	public void ThrowException() {
		throw new Exception("Exception Message");
	}

	[AllowAnonymous]
	[HttpPost(nameof(InvalidModel))]
	public SampleModel InvalidModel(SampleModel input) {
		return input;
	}

	[AllowAnonymous]
	[HttpGet(nameof(Log))]
	public SampleModel Log(LogLevel level, string message = "") {
		Instant now = clock.Now();
		switch (level) {
			case LogLevel.Trace:
				LogTrace(logger, now, message);
				break;
			case LogLevel.Debug:
				LogDebug(logger, now, message);
				break;
			case LogLevel.Information:
				LogInformation(logger, now, message);
				break;
			case LogLevel.Warning:
				LogWarning(logger, now, message);
				break;
			case LogLevel.Error:
				LogError(logger, now, message);
				break;
			case LogLevel.Critical:
				LogCritical(logger, now, message);
				break;
			case LogLevel.None:
			default:
				throw new UnsupportedEnumException<LogLevel>(level);
		}

		return new SampleModel(0, Guid.Empty, "Text", level);
	}

	[HttpGet(nameof(NotExistedPermissionNeeded))]
	[AuthorizationPermission(Permissions.PublicResourceRead)]
	public Task NotExistedPermissionNeeded() {
		return Task.CompletedTask;
	}

	[HttpGet(nameof(ProtectedPermissionNeeded))]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public Task ProtectedPermissionNeeded() {
		return Task.CompletedTask;
	}

	[HttpGet(nameof(EvenIdNeeded))]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	[AuthorizationExpression("id % 2 == 0")]
	public Task EvenIdNeeded(int id) {
		return Task.CompletedTask;
	}

	[HttpGet(nameof(InvalidAuthzExpression))]
	[AuthorizationExpression("i % 2 == 0")]
	public Task InvalidAuthzExpression(int id) {
		return Task.CompletedTask;
	}

	[HttpPost(nameof(AuthzOnComplexParam))]
	[AuthorizationExpression("model.ID < 10")]
	public Task AuthzOnComplexParam(SampleModel model) {
		return Task.CompletedTask;
	}

	[AllowAnonymous]
	[HttpGet(nameof(ScopedCreate))]
	public Task<string> ScopedCreate([ScopedParameterExpression("User.GlobalID")] Guid ownerId, string title) {
		return Task.FromResult($"{title}@{ownerId}");
	}

	[AllowAnonymous]
	[HttpPost(nameof(ScopedList))]
	public Task<SampleModel> ScopedList(
		[ScopedParameterExpression(@"!User.Roles.Contains(""Manager"")", nameof(SampleModel.GlobalID), "User.GlobalID")]
		[ScopedParameterExpression(nameof(SampleModel.ID), "42")]
		SampleModel model
	) {
		return Task.FromResult(model);
	}

	[LoggerMessage(Level = LogLevel.Trace, Message = "LogTrace is being called at {instant} with message `{message}`")]
	internal static partial void LogTrace(ILogger logger, Instant instant, string message);

	[LoggerMessage(Level = LogLevel.Debug, Message = "LogDebug is being called at {instant} with message `{message}`")]
	internal static partial void LogDebug(ILogger logger, Instant instant, string message);

	[LoggerMessage(Level = LogLevel.Information, Message = "LogInformation is being called at {instant} with message `{message}`")]
	internal static partial void LogInformation(ILogger logger, Instant instant, string message);

	[LoggerMessage(Level = LogLevel.Warning, Message = "LogWarning is being called at {instant} with message `{message}`")]
	internal static partial void LogWarning(ILogger logger, Instant instant, string message);

	[LoggerMessage(Level = LogLevel.Error, Message = "LogError is being called at {instant} with message `{message}`")]
	internal static partial void LogError(ILogger logger, Instant instant, string message);

	[LoggerMessage(Level = LogLevel.Critical, Message = "LogCritical is being called at {instant} with message `{message}`")]
	internal static partial void LogCritical(ILogger logger, Instant instant, string message);
}