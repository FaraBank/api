using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class BigFileUploadedException(long uploadedFileLength, long maxAllowedFileLength) : HttpExceptionBase(HttpStatusCode.BadRequest, $"File size ({uploadedFileLength:N0} bytes) is bigger than allowed ({maxAllowedFileLength:N0} bytes)")
{
}