using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.OpenApi.Models;
using NHibernate.Util;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Services;
using Serilog;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;

namespace No1.FaraBank.Api;

public class Program
{
	protected Program() {
	}

	public static void Main(string[] args) {
		var builder = WebApplication.CreateBuilder(args);
		ConfigurationManager configuration = builder.Configuration;

		Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

		configuration.ProcessDockerSecretFile("Serilog:WriteTo:1:Args:apiKey");
		builder.Services.AddSerilog((_, lc) => lc.ReadFrom.Configuration(configuration));

		var environment = builder.Environment;
		var thisAssembly = Assembly.GetExecutingAssembly();
		var buildInstant = thisAssembly.GetCustomAttribute<AssemblyMetadataAttribute>()?.Value ?? "Undefined";
		Log.Logger.Information("Starting in {Environment} environment. Built at: {BuildInstant} UTC", environment.EnvironmentName, buildInstant);

		var developmentConfig = DevelopmentConfig.Get(builder.Configuration);

		// Atofac
		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder => {
			containerBuilder.RegisterType<ClockService>().AsSelf().As<IClockContract>().InstancePerLifetimeScope();
			foreach (var config in thisAssembly.GetTypes().Where(t => t.Name.EndsWith("Config") && !t.IsAbstract && !t.IsInterface && t.IsClass)) {
				containerBuilder.Register(_ => configuration.GetSection(config.Name).Get(config)!).AsSelf().SingleInstance();
			}

			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => t.Name.EndsWith("Repo")).AsSelf();
			containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
		});

		// Exception handling
		builder.Services.AddProblemDetails(options => {
			options.CustomizeProblemDetails = context => {
				context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
				context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
			};
		});
		builder.Services.Configure<JsonOptions>(options => options.SerializerOptions.WriteIndented = developmentConfig.FormatResponseJson);
		builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

		// Authentication
		var authConfig = AuthenticationExtendedConfig.Get(builder.Configuration);
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddControllers()
			.AddJsonOptions(options => options.JsonSerializerOptions.WriteIndented = developmentConfig.FormatResponseJson)
			.ConfigureApplicationPartManager(x => EnvironmentControllerFeatureProvider.Register(x, environment));
		builder.Services.AddSwaggerGen(options => {
			options.IncludeXmlComments(thisAssembly);

			options.OperationFilter<AddHeaderOperationFilter>("correlationId", "Correlation Id for the request", false);
			options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
			options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
			options.OperationFilter<SecurityRequirementsOperationFilter>();
			options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme {
				Type = SecuritySchemeType.OAuth2,
				Flows = new OpenApiOAuthFlows {
					AuthorizationCode = new OpenApiOAuthFlow {
						AuthorizationUrl = new Uri($"{authConfig.PublicUrl}/protocol/openid-connect/auth"),
						TokenUrl = new Uri($"{authConfig.PublicUrl}/protocol/openid-connect/token"),
						Scopes = new Dictionary<string, string> {
							{ "openid", "OpenID Connect" },
							{ "profile", "User Profile" },
							{ "email", "Email Address" },
						},
					},
				},
			});
			options.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
				{
					new OpenApiSecurityScheme
					{
						Reference = new OpenApiReference
						{
							Type = ReferenceType.SecurityScheme,
							Id = "oauth2",
						},
					},
					new[] { "openid", "profile", "email" }
				},
			});
		});

		builder.Services.AddCors(options => options.AddDefaultPolicy(CorsConfig.Get(builder.Configuration).Config));
		builder.Services.ConfigAuthentication(authConfig);
		builder.Services.AddNHibernate(builder.Configuration);

		// Allow services to access the current HttpContext and User
		builder.Services.AddHttpContextAccessor();

		var app = builder.Build();

		app.UseSerilogRequestLogging();
		app.UseExceptionHandler();

		app.UseSwagger();
		app.UseSwaggerUI(options => {
			options.OAuthClientId(authConfig.ClientID);
			options.OAuthClientSecret(authConfig.ClientSecret); // Optional
			options.OAuthRealm(authConfig.Realm);
			options.OAuthAppName("SwaggerUI");
			options.OAuthUsePkce();
		});

		// CORS must run before authentication/authorization so preflight requests
		// are handled without requiring an authenticated user.
		app.UseCors();
		app.UseAuthentication();
		app.UseAuthorization();
		app.UseHttpsRedirection();
		app.MapControllers();

		app.Run();
	}
}