using Autofac;
using Autofac.Extensions.DependencyInjection;
using No1.FaraBank.Api.Autofac;
using No1.OpenSearchCommons;
using System.Configuration;
using System.Reflection;

namespace No1.FaraBank.Api.Extensions;

internal static class ProgramAutofacExtensions
{
	internal static void ConfigureAutofac(this WebApplicationBuilder builder) {
		var thisAssembly = Assembly.GetExecutingAssembly();
		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder => {
			_ = thisAssembly.GetTypes()
				.Where(t => Implements<IAutoRegisterConfig>(t))
				.Select(x => RegisterConfig(x, containerBuilder, builder.Configuration));
			containerBuilder.Register(_ => builder.Configuration.GetSection(nameof(OpenSearchConfig)).Get<OpenSearchConfig>()!).As<OpenSearchConfig>().SingleInstance();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<IAutoRegisterContractService>(t)).AsImplementedInterfaces();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<IAutoRegisterSelfService>(t)).AsSelf();
		});
	}

	private static object RegisterConfig(Type t, ContainerBuilder containerBuilder, Microsoft.Extensions.Configuration.ConfigurationManager configuration) {
		return containerBuilder.Register(_ => configuration.GetSection(t.Name).Get(t) ?? throw new ConfigurationErrorsException($"Unable to load {t}")).As(t).SingleInstance();
	}

	private static bool Implements<T>(Type type)
		where T : IAutoRegisterInterface {
		return type.IsClass && !type.IsAbstract && !type.IsInterface && type.GetInterface(typeof(T).FullName!).HasValue();
	}
}