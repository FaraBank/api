using System.Collections.Specialized;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentNHibernate.Conventions;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using No1.Commons.Extensions;
using No1.EnvBasedEndpoints;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Services;
using Serilog;
using Swashbuckle.AspNetCore.Filters;

namespace No1.FaraBank.Api;

public class Program
{
    private static readonly string[] OAuth2Scopes = ["openid", "profile", "email"];

    protected Program()
    {
    }

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        ConfigurationManager configuration = builder.Configuration;

        Serilog.Debugging.SelfLog.Enable(msg => Console.WriteLine("SERILOG ERROR: " + msg));
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
        builder.Host.UseSerilog();

        var environment = builder.Environment;
        var thisAssembly = Assembly.GetExecutingAssembly();
        var buildInstant = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildInstant"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
        var buildHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("BuildHash"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
        var commitHash = thisAssembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key.Equals("CommitHash"))?.Value?.OnEmpty("Unavailable") ?? "Undefined";
        Console.WriteLine($"Starting in {environment.EnvironmentName} environment. Built at: {buildInstant} UTC");
        Log.Logger.Information("Starting in {Environment} environment. Built at: {BuildInstant} UTC", environment.EnvironmentName, buildInstant);

        var developmentConfig = DevelopmentConfig.Get(builder.Configuration);

        // Atofac
        builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
        builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
        {
            containerBuilder.RegisterType<ClockService>().AsSelf().As<IClockContract>().InstancePerLifetimeScope();
            foreach (var config in thisAssembly.GetTypes().Where(t => t.Name.EndsWith("Config") && !t.IsAbstract && !t.IsInterface && t.IsClass))
            {
                containerBuilder.Register(_ => configuration.GetSection(config.Name).Get(config)!).AsSelf().SingleInstance();
            }

            containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => t.Name.EndsWith("Repo")).AsSelf();
            containerBuilder.RegisterAssemblyTypes(thisAssembly).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
        });

        // Exception handling
        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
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
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "FaraBank",
                Description = $"Built at [**{buildInstant} (UTC)**]. Build hash: [***{buildHash}***], Commit hash: [***{commitHash}***].",
            });
            options.IncludeXmlComments(thisAssembly);

            options.OperationFilter<AddHeaderOperationFilter>("correlationId", "Correlation Id for the request", false);
            options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
            options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
            options.OperationFilter<SecurityRequirementsOperationFilter>();
            options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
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
                    OAuth2Scopes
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
        app.UseSwaggerUI(options =>
        {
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

    private static void ConfigJsonOptions(JsonSerializerOptions jsonSerializerOptions, DevelopmentConfig developmentConfig)
    {
        jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        jsonSerializerOptions.WriteIndented = developmentConfig.WriteIndented;
    }
}