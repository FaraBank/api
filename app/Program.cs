using Autofac;
using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using Microsoft.OpenApi.Models;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Repos;
using No1.FaraBank.Api.Repos.Conventions;
using No1.FaraBank.Api.Repos.Shared;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;
using ISession = Microsoft.AspNetCore.Http.ISession;

namespace No1.FaraBank.Api;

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
            options.OperationFilter<AddHeaderOperationFilter>("correlationId", "Correlation Id for the request", false);
            options.OperationFilter<AddResponseHeadersFilter>(); // [SwaggerResponseHeader]
            options.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
            options.OperationFilter<SecurityRequirementsOperationFilter>();
            options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
                In = ParameterLocation.Header,
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey
            });
        });

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        var database = PostgreSQLConfiguration
            .Standard
            .ConnectionString(connectionString)
            .Dialect<PostgreSQLDialect>();

        var sessionFactory = Fluently.Configure()
            .Database(database)
            .Mappings(MapEntities)
            .BuildSessionFactory();

        builder.Services.AddSingleton(sessionFactory);
        builder.Services.AddScoped(sp => sp.GetService<ISessionFactory>()!.OpenSession());
        builder.Services.AddScoped(sp => new BankAccountRepo(sp.GetService<NHibernate.ISession>()!));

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

    private static void MapEntities(MappingConfiguration m)
    {
        var autoPersistenceModel = AutoMap
            .AssemblyOf<Program>()
            .Where(t => t.Name.EndsWith("Entity"))
            .Conventions.Add<TableNameConvention>()
            .Conventions.Add<SnakeCaseColumnNameConvention>()
            .Conventions.Add<SnakeCaseForeignKeyConvention>()
            .Conventions.Add<SnakeCaseIdConvention>()
            ;
        var autoMappingsContainer = m.AutoMappings.Add(autoPersistenceModel);
    }

    private static void InitializeDependencyInjector()
    {
        var autofacBuilder = new ContainerBuilder();
        Container = autofacBuilder.Build();
    }
}