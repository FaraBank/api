using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class DynamicEntityNotFoundException : HttpExceptionBase
{
	public DynamicEntityNotFoundException(Type entityType, Guid globalId) : base(HttpStatusCode.BadRequest, $"{entityType.Name} with GlobalID: {globalId} could not be found.") {
	}

	public DynamicEntityNotFoundException(Type entityType, Guid globalId, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"{entityType.Name} with GlobalID: {globalId} belongging to {ownerGlobalId} could not be found.") {
	}

	public DynamicEntityNotFoundException(Type entityType, long id) : base(HttpStatusCode.BadRequest, $"{entityType.Name} with ID: {id} could not be found.") {
	}

	public DynamicEntityNotFoundException(Type entityType, long id, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"{entityType.Name} with ID: {id} belonging to {ownerGlobalId} could not be found.") {
	}

	public DynamicEntityNotFoundException(Type entityType, string property, object value) : base(HttpStatusCode.BadRequest, $"{entityType.Name} with property {property} `{value}` could not be found.") {
	}
}