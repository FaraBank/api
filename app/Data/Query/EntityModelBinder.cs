using Microsoft.AspNetCore.Mvc.ModelBinding;
using No1.Commons.Utility;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Data.Query;

public class EntityModelBinder(NHibernate.ISession session) : IModelBinder
{
	public Task BindModelAsync(ModelBindingContext bindingContext) {
		var entityType = bindingContext.ModelMetadata.ModelType;
		var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

		if (value == null) {
			return Task.CompletedTask;
		}

		var longId = value.ParseAs<long>();
		var uuidId = value.ParseAs<Guid>();

		if (longId == null && uuidId == null) {
			throw new BadHttpRequestException($"Unale to convert {value} to long or uuid.");
		}

		if (longId.HasValue && uuidId.HasValue) {
			throw new BadHttpRequestException("Both long and uuid has value!");
		}

		var alias = entityType.Name;

		var entity = longId.HasValue
			? (session.Get(entityType, longId) ?? throw new DynamicEntityNotFoundException(entityType, longId.Value))
			: (session.CreateQuery($"from {alias} as {alias} where {alias}.{nameof(EntityBase.GlobalID)} = ?").SetGuid(0, uuidId!.Value).UniqueResult() ?? throw new DynamicEntityNotFoundException(entityType, uuidId.Value));

		bindingContext.Result = ModelBindingResult.Success(entity);
		return Task.CompletedTask;
	}
}