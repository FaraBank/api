using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class ForbiddenException(string? message = null) : HttpExceptionBase(HttpStatusCode.Forbidden, message);