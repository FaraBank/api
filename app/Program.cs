using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos;
using No1.FaraBank.Api.Services;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;

namespace No1.FaraBank.Api;

public class Program
{
	protected Program()
	{
	}

	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);
		var environment = builder.Environment;
		var buildInstant = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyMetadataAttribute>()?.Value ?? "Undefined";
		Console.WriteLine($"Starting in {environment.EnvironmentName} environment. Built at: {buildInstant}");

		builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

		// Configure Autofac-specific registrations. The AutofacServiceProviderFactory
		// will automatically populate registrations from builder.Services; use
		// ConfigureContainer to add or override registrations directly with Autofac.
		builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
		{
			// Example: register concrete types (scoped / per-request)
			containerBuilder.RegisterType<ClockService>().AsSelf().As<IClockContract>().InstancePerLifetimeScope();
			containerBuilder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).Where(t => t.Name.EndsWith("Repo")).AsSelf();
			containerBuilder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
		});

		var authConfig = AuthenticationExtendedConfig.Get(builder.Configuration);
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddControllers();
		builder.Services.AddSwaggerGen(options =>
		{
			options.IncludeXmlComments(Assembly.GetExecutingAssembly());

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
					new[] { "openid", "profile", "email" }
				},
			});
		});

		builder.Services.AddCors(options =>
		{
			options.AddDefaultPolicy(policy =>
			{
				policy.AllowAnyOrigin()
					  .AllowAnyMethod()
					  .AllowAnyHeader();
			});
		});

		builder.Services.ConfigAuthentication(builder.Configuration);
		builder.Services.AddNHibernate(builder.Configuration);

		// Allow services to access the current HttpContext and User
		builder.Services.AddHttpContextAccessor();

		var app = builder.Build();

		app.Use(async (ctx, next) =>
		{
			try
			{
				await next();
			}
			catch (Exception ex)
			{
				ctx.Response.ContentType = "text/plain";
				await ctx.Response.WriteAsync(ex.ToString());
			}
		});

		// Configure the HTTP request pipeline.
		app.UseSwagger();
		app.UseSwaggerUI(options =>
		{
			options.OAuthClientId(authConfig.ClientID);
			options.OAuthClientSecret(authConfig.ClientSecret); // Optional
			options.OAuthRealm(authConfig.Realm);
			options.OAuthAppName("SwaggerUI");
			options.OAuthUsePkce();
		});
		app.UseAuthentication();
		app.UseAuthorization();
		app.UseCors();
		app.UseHttpsRedirection();
		app.MapControllers();

		app.Run();
	}
}