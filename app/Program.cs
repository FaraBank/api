using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.LocalOnly;
using No1.FaraBank.Api.Services;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;

namespace No1.FaraBank.Api;

public class Program
{
	protected Program() {
	}

	public static void Main(string[] args) {
		var builder = WebApplication.CreateBuilder(args);
		var environment = builder.Environment;
		var buildInstant = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyMetadataAttribute>()?.Value ?? "Undefined";
		Console.WriteLine($"Starting in {environment.EnvironmentName} environment. Built at: {buildInstant}");

		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder => {
			containerBuilder.RegisterType<ClockService>().AsSelf().As<IClockContract>().InstancePerLifetimeScope();
			containerBuilder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).Where(t => t.Name.EndsWith("Repo")).AsSelf();
			containerBuilder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
		});

		var authConfig = AuthenticationExtendedConfig.Get(builder.Configuration);
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddControllers().ConfigureApplicationPartManager(x => EnvironmentControllerFeatureProvider.Register(x, environment));
		builder.Services.AddSwaggerGen(options => {
			options.IncludeXmlComments(Assembly.GetExecutingAssembly());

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

		// Configure the HTTP request pipeline.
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