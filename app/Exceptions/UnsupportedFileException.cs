using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UnsupportedFileException(string extention, string allowedExtensions) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Extention `{extention}` is not allowed. Allowed extensions are {allowedExtensions}.")
{
}