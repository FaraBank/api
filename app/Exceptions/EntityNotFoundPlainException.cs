using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class EntityNotFoundPlainException(Type entityType, Guid entityGlobalId) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Entity {entityType.Name} with id `{entityGlobalId}` not found.")
{
}