using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Modules.ClientVersion;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Client;

public class ExpiredClientVersionException(ClientVersionProtected clientVersion) : HttpExceptionBase(HttpStatusCode.UpgradeRequired, $"Client has been expired and no longer works. Please upgrade at {clientVersion.Client.Latest?.GetLink}")
{
}