using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UncompleteFileUploadException(string message) : HttpExceptionBase(HttpStatusCode.BadRequest, message)
{
}