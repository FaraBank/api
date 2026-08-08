using Microsoft.AspNetCore.Mvc.ModelBinding;
using No1.FaraBank.Api.Exceptions;

namespace No1.FaraBank.Api.Data.Query;

public class EntityModelBinder(NHibernate.ISession session) : IModelBinder
{
	public Task BindModelAsync(ModelBindingContext bindingContext) {
		var entityType = bindingContext.ModelMetadata.ModelType;
		var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

		if (value == null) {
			return Task.CompletedTask;
		}

		if (!long.TryParse(value, out long id)) {
			throw new BadHttpRequestException($"Unale to convert {value} to long");
		}

		var entity = session.Get(entityType, id) ?? throw new DynamicEntityNotFoundException(entityType, id);

		bindingContext.Result = ModelBindingResult.Success(entity);
		return Task.CompletedTask;
	}
}