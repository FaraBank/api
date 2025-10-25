
using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using Microsoft.OpenApi.Models;
using NHibernate;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;

namespace Farabank;

/// <summary>
/// 
/// </summary>
public class Program
{
    private static IContainer? Container { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="args">
    /// 
    /// </param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen(options =>
        {
            options.IncludeXmlComments(Assembly.GetExecutingAssembly());

            //options.ExampleFilters();
            options.OperationFilter<AddHeaderOperationFilter>("correlationId", "Correlation Id for the request", false); // adds any string you like to the request headers - in this case, a correlation id
            options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
            options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>(); // Adds "(Auth)" to the summary so that you can see which endpoints have Authorization
            options.OperationFilter<SecurityRequirementsOperationFilter>();
            options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
                In = ParameterLocation.Header,
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey
            });

        });

        var sessionFactory = Fluently.Configure()
            .Database(SQLiteConfiguration.Standard.InMemory)
            .Mappings(m => m.AutoMappings.Add(AutoMap.AssemblyOf<Program>().Where(t => t.Name.EndsWith("Entity"))))
            .BuildSessionFactory();

        builder.Services.AddSingleton<ISessionFactory>(sessionFactory);

        var app = builder.Build();


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }

    private static void InitializeDependencyInjector()
    {
        var autofacBuilder = new ContainerBuilder();
        Container = autofacBuilder.Build();
    }
}
