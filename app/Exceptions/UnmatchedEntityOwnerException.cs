using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Models.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UnmatchedEntityOwnerException(Guid providedOwnerGlobalId, IOwnedEntity ownedEntity) : HttpExceptionBase(HttpStatusCode.Forbidden, "You are not allowed to upload file for others.", $"Entity of type `{ownedEntity.GetType().Name}` with global id `{(ownedEntity as EntityBase)!.GlobalID}` has owner `{ownedEntity.OwnerGlobalID}`, not `{providedOwnerGlobalId}`")
{
}