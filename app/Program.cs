using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.HttpLogging;
using No1.asp.NET.Commons.Extensions;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Logging;
using No1.FaraBank.Api.Services.Security.Scope;
using No1.OpenSearchCommons;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Debugging;
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClientVersionCheckFilter = No1.FaraBank.Api.Modules.Client.ClientVersionCheckFilter;

namespace No1.FaraBank.Api;

public class Program
{
	protected Program() {
	}

	public static async Task Main(string[] args) {
		TypeDescriptor.AddAttributes(typeof(Type), new TypeConverterAttribute(typeof(TextTypeConverter)));

		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
		ConfigurationManager configuration = builder.Configuration;

		SelfLog.Enable(msg => Console.WriteLine("SERILOG ERROR: " + msg));
		Log.Logger = new LoggerConfiguration()
			.ReadFrom.Configuration(configuration)
			.Enrich.FromLogContext()
			.Enrich.With<ActivityEnricher>()
			.CreateLogger();
		builder.Host.UseSerilog();

		// Atofac
		builder.ConfigureAutofac();

		builder.Services.AddOpenTelemetry().WithTracing(b => b
			.AddAspNetCoreInstrumentation()
			.AddHttpClientInstrumentation()
		);

		builder.Services.AddHttpLogging(options => {
			options.LoggingFields = HttpLoggingFields.All;

			options.RequestBodyLogLimit = 10 * 1024;
			options.ResponseBodyLogLimit = 10 * 1024;

			options.CombineLogs = true;

			// If you specifically want Authorization visible:
			options.RequestHeaders.Add("Authorization");
		});

		IWebHostEnvironment environment = builder.Environment;
		Assembly thisAssembly = Assembly.GetExecutingAssembly();
		string buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.Otherwise("Unavailable") ?? "Undefined";
		Console.WriteLine($"Starting in {environment.EnvironmentName} environment. Built at: {buildInstant} UTC");
		Log.Logger.Information("Starting in {Environment} environment. Built at: {BuildInstant} UTC", environment.EnvironmentName, buildInstant);

		DevelopmentConfig devConfig = configuration.GetNeededConfig<DevelopmentConfig>();
		OAuth2Config authConfig = configuration.GetNeededConfig<OAuth2Config>();
		SwaggerConfig swaggerConfig = configuration.GetNeededConfig<SwaggerConfig>();
		SecurityMappingConfig securityMappingConfig = configuration.GetNeededConfig<SecurityMappingConfig>();

		builder.EnableStorage();

		builder.RegisterOpenSearchCertificateSignedHttpClient();

		// Health check.
		builder.EnableHealth();

		// Exception handling
		builder.Services.AddProblemDetails(options => {
			options.CustomizeProblemDetails = context => {
				context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
				context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
			};
		});
		builder.Services.Configure<JsonOptions>(options => ConfigJsonOptions(options.SerializerOptions, devConfig));
		builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

		// Authentication
		builder.Services.AddEndpointsApiExplorer();
		builder.Services
			.AddControllers(options => {
				options.Filters.Add<ScopedParameterExpressionActionFilter>(int.MaxValue);
				options.Filters.Add<ClientVersionCheckFilter>();
				options.ModelBinderProviders.Insert(0, new ProgramModelBinderProvider());
			})
			.AddJsonOptions(options => ConfigJsonOptions(options.JsonSerializerOptions, devConfig))
			.ConfigureApplicationPartManager(x => EnvironmentControllerFeatureProvider.Register(x, environment));
		builder.EnableSwagger(authConfig);

		builder.Services.AddCors(options => options.AddDefaultPolicy(CorsConfig.Get(builder.Configuration).Config));
		builder.Services.ConfigAuthentication(authConfig);
		builder.Services.AddNHibernate(builder.Configuration);

		// Allow services to access the current HttpContext and User
		builder.Services.AddHttpContextAccessor();

		builder.Services.AddAuthorization();

		WebApplication app = builder.Build();
		app.UseHttpLogging();

		// CORS must run before authentication/authorization so preflight requests
		// are handled without requiring an authenticated user.
		app.UseCors();
		app.UseNHibernate();

		await app.PersistSecurityMappings(securityMappingConfig);
		app.UseSerilogRequestLogging();
		app.UseExceptionHandler();

		app.EnableSwagger(authConfig, swaggerConfig);

		app.UseAuthentication();
		app.UseAuthorization();
		app.UseHttpsRedirection();
		app.MapControllers();
		app.UseHealth();
		await app.UseStorage();

		if (app.Environment.EnvironmentName.Equals("test", StringComparison.InvariantCultureIgnoreCase)) {
			app.UseMiddleware<TestNameExtractorMiddleware>();
		}

		await app.RunAsync();
	}

	private static void ConfigJsonOptions(JsonSerializerOptions jsonSerializerOptions, DevelopmentConfig developmentConfig) {
		jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
		jsonSerializerOptions.WriteIndented = developmentConfig.WriteIndented;
	}
}