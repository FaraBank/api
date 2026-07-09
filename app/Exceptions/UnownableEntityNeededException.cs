using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UnownableEntityNeededException(Type ownableEntityType) : HttpExceptionBase(HttpStatusCode.Forbidden, $"Entity {ownableEntityType.Name} is ownable. Entity must be not ownable.")
{
}