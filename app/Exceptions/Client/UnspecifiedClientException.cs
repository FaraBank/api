using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Services.Client;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Client;

public class UnspecifiedClientException() : HttpExceptionBase(HttpStatusCode.BadRequest, $"Client version key is not specified in header `{ClientVersionCheckFilter.ClientVersionHeaderKey}`")
{
}