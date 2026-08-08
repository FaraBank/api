using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using No1.FaraBank.Api.Models.Core;
using NodaTime;

namespace No1.FaraBank.Api.Data.Query;

public class ProgramModelBinderProvider : IModelBinderProvider
{
	public IModelBinder? GetBinder(ModelBinderProviderContext context) {
		if (context.Metadata.ModelType == typeof(Instant)) {
			return new BinderTypeModelBinder(typeof(InstantModelBinder));
		}

		if (context.Metadata.ModelType.IsAssignableTo(typeof(EntityBase))) {
			return new BinderTypeModelBinder(typeof(EntityModelBinder));
		}

		return null;
	}
}