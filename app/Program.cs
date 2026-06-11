using Autofac.Core;
using Microsoft.AspNetCore.Http.Json;
using No1.Commons.Extensions;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Exceptions.Core;
using Serilog;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace No1.FaraBank.Api;

public class Program
{
	protected Program() {
	}

	public static void Main(string[] args) {
		var builder = WebApplication.CreateBuilder(args);
		ConfigurationManager configuration = builder.Configuration;

		Serilog.Debugging.SelfLog.Enable(msg => Console.WriteLine("SERILOG ERROR: " + msg));
		Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
		builder.Host.UseSerilog();

		var environment = builder.Environment;
		var thisAssembly = Assembly.GetExecutingAssembly();
		var buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
		Console.WriteLine($"Starting in {environment.EnvironmentName} environment. Built at: {buildInstant} UTC");
		Log.Logger.Information("Starting in {Environment} environment. Built at: {BuildInstant} UTC", environment.EnvironmentName, buildInstant);

		var developmentConfig = DevelopmentConfig.Get(builder.Configuration);

		// Health check.
		var healthConfig = HealthConfig.Get(configuration);
		if (healthConfig.Enabled) {
			builder.Services.AddHealthChecks();
			builder.Services.AddHealthChecksUI().AddSqliteStorage($"Data Source=sqlite.db");
		}

		// Atofac
		builder.ConfigureAutofac();

		// Exception handling
		builder.Services.AddProblemDetails(options => {
			options.CustomizeProblemDetails = context => {
				context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
				context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
			};
		});
		builder.Services.Configure<JsonOptions>(options => ConfigJsonOptions(options.SerializerOptions, developmentConfig));
		builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

		// Authentication
		var authConfig = AuthenticationExtendedConfig.Get(builder.Configuration);
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddControllers()
			.AddJsonOptions(options => ConfigJsonOptions(options.JsonSerializerOptions, developmentConfig))
			.ConfigureApplicationPartManager(x => EnvironmentControllerFeatureProvider.Register(x, environment));
		builder.EnableSwagger(authConfig);

		builder.Services.AddCors(options => options.AddDefaultPolicy(CorsConfig.Get(builder.Configuration).Config));
		builder.Services.ConfigAuthentication(authConfig);
		builder.Services.AddNHibernate(builder.Configuration);

		// Allow services to access the current HttpContext and User
		builder.Services.AddHttpContextAccessor();

		var app = builder.Build();

		app.UseSerilogRequestLogging();
		app.UseExceptionHandler();

		app.UseSwagger();
		app.EnableSwaggerUI(authConfig);

		if (healthConfig.Enabled) {
			app.MapHealthChecks(healthConfig.Url).RequireHost(healthConfig.RequiredHosts).Secure(healthConfig.SecurityExpression);
		}

		// CORS must run before authentication/authorization so preflight requests
		// are handled without requiring an authenticated user.
		app.UseCors();

		app.UseAuthentication();
		app.UseAuthorization();
		app.UseHttpsRedirection();
		app.MapControllers();
		app.UseRouting().UseEndpoints(config => config.MapHealthChecksUI());

		app.Run();
	}

	private static void ConfigJsonOptions(JsonSerializerOptions jsonSerializerOptions, DevelopmentConfig developmentConfig) {
		jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
		jsonSerializerOptions.WriteIndented = developmentConfig.WriteIndented;
	}
}