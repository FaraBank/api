using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Client;

public class UndefinedClientException(string clientVersionKey) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Client `{clientVersionKey}` is not defined.");