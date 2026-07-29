using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class EntityNotFoundPlainException : HttpExceptionBase
{
	public EntityNotFoundPlainException(Type entityType, Guid globalId) : base(HttpStatusCode.BadRequest, $"Entity of type {entityType.Name} with GlobalID: {globalId} could not be found.") {
	}

	public EntityNotFoundPlainException(Type entityType, Guid globalId, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"Entity of type {entityType.Name} with GlobalID: {globalId} belongging to {ownerGlobalId} could not be found.") {
	}

	public EntityNotFoundPlainException(Type entityType, long id) : base(HttpStatusCode.BadRequest, $"Entity of type {entityType.Name} with ID: {id} could not be found.") {
	}

	public EntityNotFoundPlainException(Type entityType, long id, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"Entity of type {entityType.Name} with ID: {id} belongging to {ownerGlobalId} could not be found.") {
	}

	public EntityNotFoundPlainException(Type entityType, string property, object value) : base(HttpStatusCode.BadRequest, $"Entity of type {entityType.Name} with property {property} `{value}` could not be found.") {
	}
}