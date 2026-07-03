using Autofac;
using Autofac.Extensions.DependencyInjection;
using No1.FaraBank.Api.Autofac;
using No1.OpenSearchCommons;
using Serilog;
using System.Configuration;
using System.Reflection;

namespace No1.FaraBank.Api.Extensions;

internal static class ProgramAutofacExtensions
{
	internal static void ConfigureAutofac(this WebApplicationBuilder builder) {
		var thisAssembly = Assembly.GetExecutingAssembly();
		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder => {
			var iConfigTypes = thisAssembly.GetTypes().Where(t => Implements<IConfig>(t)).ToArray();
			foreach (var type in iConfigTypes) {
				RegisterConfig(type, containerBuilder, builder.Configuration);
			}

			containerBuilder.Register(_ => builder.Configuration.GetSection(nameof(OpenSearchConfig)).Get<OpenSearchConfig>()!).As<OpenSearchConfig>().SingleInstance();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<IContract>(t)).AsImplementedInterfaces();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<ISelf>(t)).AsSelf();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => Implements<ISingleton>(t)).AsImplementedInterfaces().SingleInstance();
		});
	}

	private static void RegisterConfig(Type t, ContainerBuilder containerBuilder, Microsoft.Extensions.Configuration.ConfigurationManager configuration) {
		containerBuilder.Register(_ => configuration.GetSection(t.Name).Get(t) ?? throw new ConfigurationErrorsException($"Unable to load {t}")).As(t).SingleInstance();
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S2629:Logging templates should be constant", Justification = "_")]
	private static bool Implements<T>(Type type)
		where T : IDependency {
		var result = type.IsClass && !type.IsAbstract && !type.IsInterface && type.GetInterface(typeof(T).FullName!).HasValue();
		Log.Logger.Information($"Type {type.Name} is {(result ? string.Empty : "NOT")} implementing {typeof(T).Name}");
		return result;
	}
}