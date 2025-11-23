using Autofac;
using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using Microsoft.OpenApi.Models;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Repos;
using No1.FaraBank.Api.Repos.Conventions;
using No1.FaraBank.Api.Repos.Shared;
using No1.NHibernateNodaTime;
using Swashbuckle.AspNetCore.Filters;
using System.Data.Common;
using System.Data.SQLite;
using System.Reflection;
using NHCfg = NHibernate.Cfg.Configuration;

namespace No1.FaraBank.Api;

/// <summary>
/// 
/// </summary>
public class Program
{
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

        builder.Services.AddNHibernate(builder.Configuration);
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
}