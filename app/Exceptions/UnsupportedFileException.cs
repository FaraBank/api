using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UnsupportedFileException(string extension, string allowedExtensions) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Extension `{extension}` is not allowed. Allowed extensions are {allowedExtensions}.")
{
}