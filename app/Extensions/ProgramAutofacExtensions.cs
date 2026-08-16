using Autofac;
using Autofac.Extensions.DependencyInjection;
using No1.FaraBank.Api.Autofac;
using No1.OpenSearchCommons;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace No1.FaraBank.Api.Extensions;

internal static class ProgramAutofacExtensions
{
	internal static void ConfigureAutofac(this WebApplicationBuilder builder) {
		Assembly thisAssembly = Assembly.GetExecutingAssembly();
		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder => {
			Type[] iConfigTypes = thisAssembly.GetTypes().Where(t => Implements<IConfig>(t)).ToArray();
			foreach (Type type in iConfigTypes) {
				RegisterConfig(type, containerBuilder, builder);
			}

			containerBuilder.Register(_ => builder.Configuration.GetSection(nameof(OpenSearchConfig)).Get<OpenSearchConfig>()!).As<OpenSearchConfig>().SingleInstance();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<IContract>(t)).AsImplementedInterfaces();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<ISelf>(t)).AsSelf();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<ISingleton>(t)).AsImplementedInterfaces().SingleInstance();
		});
	}

	private static void RegisterConfig(Type type, ContainerBuilder containerBuilder, WebApplicationBuilder builder) {
		containerBuilder.Register(_ => builder.Configuration.GetSection(type.Name).Get(type) ?? throw new ConfigurationErrorsException($"Unable to load `{type}` from configuration. Environment: {builder.Environment.EnvironmentName}")).As(type).SingleInstance();
	}

	[SuppressMessage("Major Code Smell", "S2629:Logging templates should be constant", Justification = "_")]
	private static bool Implements<T>(Type type)
		where T : IDependency {
		return type.IsClass && !type.IsAbstract && !type.IsInterface && type.GetInterface(typeof(T).FullName!).HasValue();
	}
}