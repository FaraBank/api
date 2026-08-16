using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Core;

[SuppressMessage("Minor Code Smell", "S3376:Attribute, EventArgs, and Exception type names should end with the type being extended", Justification = "Keep")]
public abstract class HttpExceptionBase : Exception
{
	protected HttpExceptionBase(HttpStatusCode status, string? message = null, string? logMessage = null) : base(message ?? string.Empty) {
		Status = status;
		LogMessage = logMessage;
	}

	protected HttpExceptionBase(HttpStatusCode status, string? message, Exception? innerException, string? logMessage = null) : base(message, innerException) {
		Status = status;
		LogMessage = logMessage;
	}

	public HttpStatusCode Status { get; }

	public string? LogMessage { get; }
}