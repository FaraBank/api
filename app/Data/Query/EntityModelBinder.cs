using Microsoft.AspNetCore.Mvc.ModelBinding;
using No1.Commons.Utility;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Data.Query;

public class EntityModelBinder(ISession session) : IModelBinder
{
	public Task BindModelAsync(ModelBindingContext bindingContext) {
		Type entityType = bindingContext.ModelMetadata.ModelType;
		string? value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

		if (value == null) {
			return Task.CompletedTask;
		}

		long? longId = value.ParseAs<long>();
		Guid? uuidId = value.ParseAs<Guid>();

		if (longId == null && uuidId == null) {
			throw new BadHttpRequestException($"Unale to convert {value} to long or uuid.");
		}

		if (longId.HasValue && uuidId.HasValue) {
			throw new BadHttpRequestException("Both long and uuid has value!");
		}

		string alias = entityType.Name;

		object entity = longId.HasValue
			? session.Get(entityType, longId) ?? throw new DynamicEntityNotFoundException(entityType, longId.Value)
			: session.CreateQuery($"from {alias} as {alias} where {alias}.{nameof(EntityBase.GlobalID)} = ?").SetGuid(0, uuidId!.Value).UniqueResult() ?? throw new DynamicEntityNotFoundException(entityType, uuidId.Value);

		bindingContext.Result = ModelBindingResult.Success(entity);
		return Task.CompletedTask;
	}
}