using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Modules.ClientVersion;
using System.Net;

namespace No1.FaraBank.Api.Exceptions.Client;

public class ClientVersionEndpointVersionSupportException(ClientVersionProtected clientVersion, int endpointsVersion) : HttpExceptionBase(HttpStatusCode.UpgradeRequired, $"Client does not support this version. Please upgrade at {clientVersion.GetLink}.", $"Client version key: {clientVersion.VersionKey}, endpoints version: {endpointsVersion}")
{
}