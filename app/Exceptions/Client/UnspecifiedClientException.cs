using No1.FaraBank.Api.Exceptions.Core;
using System.Net;
using ClientVersionCheckFilter = No1.FaraBank.Api.Modules.Client.ClientVersionCheckFilter;

namespace No1.FaraBank.Api.Exceptions.Client;

public class UnspecifiedClientException() : HttpExceptionBase(HttpStatusCode.BadRequest, $"Client version key is not specified in header `{ClientVersionCheckFilter.ClientVersionHeaderKey}`")
{
}