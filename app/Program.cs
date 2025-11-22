using Autofac;
using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using Microsoft.OpenApi.Models;
using NHibernate;
using NHCfg = NHibernate.Cfg.Configuration;
using NHibernate.Dialect;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Repos;
using No1.FaraBank.Api.Repos.Conventions;
using No1.FaraBank.Api.Repos.Shared;
using No1.NHibernateNodaTime;
using Swashbuckle.AspNetCore.Filters;
using System.Data.Common;
using System.Data.SQLite;
using System.Reflection;

namespace No1.FaraBank.Api;

/// <summary>
/// 
/// </summary>
public class Program
{
    private static SQLiteConnection? connection;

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
        var environment = builder.Environment;
        System.Console.WriteLine($"Starting in {environment.EnvironmentName} environment");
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
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        /*var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        var database = PostgreSQLConfiguration
            .Standard
            .ConnectionString(connectionString)
            .Dialect<PostgreSQLDialect>();*/

        connection = new SQLiteConnection("Data Source=:memory:;Version=3;New=True;");
        connection.Open();



        var database = SQLiteConfiguration.Standard
                .InMemory()
                .ConnectionString("Data Source=:memory:;Version=3;New=True;")
                .ShowSql();

        var sessionFactory = Fluently.Configure()
            .Database(database)
            .Mappings(MapEntities)
            .ExposeConfiguration(BuildSchema)
            .BuildSessionFactory();

        builder.Services.AddSingleton(sessionFactory);
        builder.Services.AddScoped(sp => sp.GetService<ISessionFactory>()!.OpenSession(connection));
        builder.Services.AddScoped(sp => new BankAccountRepo(sp.GetService<NHibernate.ISession>()!));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        //if (app.Environment.IsDevelopment())
        //{
            app.UseSwagger();
            app.UseSwaggerUI();
        //}

        app.UseCors();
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
            .Conventions.EnableNodaTime()
        ;
        Directory.CreateDirectory("hbm");
        var autoMappingsContainer = m.AutoMappings.Add(autoPersistenceModel)
            //.ExportTo(@"./hbm")
            ;
    }

    private static void BuildSchema(NHCfg config)
    {
        new SchemaExport(config).Execute(true, true, false, connection, null);
    }
}