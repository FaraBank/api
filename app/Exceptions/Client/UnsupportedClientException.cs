using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Client;

public class UnsupportedClientException(string clientVersionKey) : HttpExceptionBase(HttpStatusCode.BadRequest, "Unsupported client version key.", $"Provided key is not supported. length: {clientVersionKey.Length}")
{
}