using Microsoft.AspNetCore.Mvc.ModelBinding;
using NodaTime.Text;

namespace No1.FaraBank.Api.Data.Query;

public class InstantModelBinder : IModelBinder
{
	public Task BindModelAsync(ModelBindingContext bindingContext) {
		var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

		if (value == null) {
			return Task.CompletedTask;
		}

		var parsedInstant = InstantPattern.General.Parse(value);
		if (!parsedInstant.Success) {
			throw new BadHttpRequestException($"value `{value}` is not valid for {typeof(NodaTime.Instant).Name}", parsedInstant.Exception);
		}

		bindingContext.Result = ModelBindingResult.Success(parsedInstant.Value);
		return Task.CompletedTask;
	}
}