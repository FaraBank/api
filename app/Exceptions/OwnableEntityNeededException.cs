using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class OwnableEntityNeededException(Guid ownerGlobalId, Type unownableEntityType) : HttpExceptionBase(HttpStatusCode.Forbidden, $"Entity {unownableEntityType.Name} is not ownable. Then providing owner {ownerGlobalId} is not allowed.")
{
}