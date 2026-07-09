using No1.Commons.Utility;
using No1.FaraBank.Api.Exceptions.Core;
using System.Linq.Expressions;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

[System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1128:Put constructor initializers on their own line", Justification = "Will be fixed in .editorconfig")]
public class EntityNotFoundGenericException<TEntity> : HttpExceptionBase
{
	public EntityNotFoundGenericException(Guid globalId) : base(HttpStatusCode.BadRequest, $"Entity of type {typeof(TEntity).Name} with GlobalID: {globalId} could not be found.") {
	}

	public EntityNotFoundGenericException(Guid globalId, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"Entity of type {typeof(TEntity).Name} with GlobalID: {globalId} belongging to {ownerGlobalId} could not be found.") {
	}

	public EntityNotFoundGenericException(long id) : base(HttpStatusCode.BadRequest, $"Entity of type {typeof(TEntity).Name} with ID: {id} could not be found.") {
	}

	public EntityNotFoundGenericException(long id, Guid ownerGlobalId) : base(HttpStatusCode.BadRequest, $"Entity of type {typeof(TEntity).Name} with ID: {id} belongging to {ownerGlobalId} could not be found.") {
	}

	public EntityNotFoundGenericException(Expression<Func<TEntity, object>> property, object value) : base(HttpStatusCode.BadRequest, $"Entity of type {typeof(TEntity).Name} with property {ExpressionUtility.GetPropertyPath(property)} `{value}` could not be found.") {
	}
}