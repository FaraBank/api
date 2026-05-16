using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using No1.FaraBank.Api.Extensions;
using System.Reflection;

namespace No1.FaraBank.Api.LocalOnly;

public class EnvironmentControllerFeatureProvider(IWebHostEnvironment environment) : ControllerFeatureProvider
{
	internal static void Register(ApplicationPartManager manager, IWebHostEnvironment environment) {
		manager.FeatureProviders.Clear();
		manager.FeatureProviders.Add(
			new EnvironmentControllerFeatureProvider(environment)
		);
	}

	protected override bool IsController(TypeInfo typeInfo) {
		if (!base.IsController(typeInfo)) {
			return false;
		}

		if (typeInfo.GetCustomAttribute<EnvironmentAttribute>() is EnvironmentAttribute environmentAttribute) {
			bool? includes = environmentAttribute.IncludedEnvironments.IsUsable() ? environmentAttribute.IncludedEnvironments.Contains(environment.EnvironmentName) : null;
			bool? excludes = environmentAttribute.ExcludedEnvironments.IsUsable() ? environmentAttribute.ExcludedEnvironments.Contains(environment.EnvironmentName) : null;

			if ((includes == true) && (excludes == true)) {
				throw new ArgumentException($"envioronment {environment.EnvironmentName} is in both including ({environmentAttribute.IncludedEnvironments}) and exluding ({environmentAttribute.ExcludedEnvironments})environments of EnvironmentAttribute");
			}

			return includes == true || excludes == false;
		}

		return true;
	}
}