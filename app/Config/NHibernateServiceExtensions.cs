namespace No1.FaraBank.Api.Config;

using System;
using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using No1.FaraBank.Api.Repos.Conventions;
using No1.NHibernateNodaTime;

/// <summary>
/// Adds nhibernate to application.
/// </summary>
public static class NHibernateServiceExtensions
{
    public static IServiceCollection AddNHibernate(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection(nameof(NHibernateExtendedConfig)).Get<NHibernateExtendedConfig>()!;
        services.AddSingleton(databaseSettings);

        var nhibernateConfig = NHibernateConfiguration(databaseSettings);

        var sessionFactory = nhibernateConfig.BuildSessionFactory();
        services.AddSingleton(sessionFactory);
        services.AddScoped(provider => provider.GetRequiredService<ISessionFactory>().OpenSession());

        return services;
    }

    public static Configuration NHibernateConfiguration(NHibernateExtendedConfig databaseConfig)
    {
        var configuration = new Configuration();

        Console.WriteLine($"DatabaseConnectionString: {databaseConfig.ConnectionString}");

        // Base configuration
        configuration.DataBaseIntegration(db =>
        {
            db.ConnectionString = databaseConfig.ConnectionString;
            db.Dialect<PostgreSQL83Dialect>();
            db.Driver<NpgsqlDriver>();
            db.LogFormattedSql = true;
            db.LogSqlInConsole = true;
        });

        FluentConfiguration fluentConfig = Fluently
            .Configure(configuration)
            .Mappings(m => MapEntities(m, databaseConfig.MappingsExportFolder));

        return fluentConfig.BuildConfiguration();
    }

    private static void MapEntities(MappingConfiguration m, string mappingsExportFolder)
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
        var autoMappingsContainer = m.AutoMappings.Add(autoPersistenceModel);
        if (!string.IsNullOrWhiteSpace(mappingsExportFolder))
        {
            Directory.CreateDirectory(mappingsExportFolder);
            autoMappingsContainer.ExportTo(mappingsExportFolder);
        }
    }
}