using Microsoft.AspNetCore.Mvc.ModelBinding;
using No1.FaraBank.Api.Contracts;
using NodaTime;
using NodaTime.Text;

namespace No1.FaraBank.Api.Data.Query;

public class InstantModelBinder(IClockContract clock) : IModelBinder
{
	public Task BindModelAsync(ModelBindingContext bindingContext) {
		string? value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

		if (value == null) {
			return Task.CompletedTask;
		}

		ParseResult<Instant> parsedInstant = InstantPattern.General.Parse(value);
		if (!parsedInstant.Success) {
			throw new BadHttpRequestException($"value `{value}` is not valid for {nameof(Instant)}. Expected format: {InstantPattern.General.Format(clock.Now("Sample"))}", parsedInstant.Exception);
		}

		bindingContext.Result = ModelBindingResult.Success(parsedInstant.Value);
		return Task.CompletedTask;
	}
}