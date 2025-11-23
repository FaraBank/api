namespace No1.FaraBank.Api.Config;

using System.Data.Common;
using NHibernate;
using NHibernate.Tool.hbm2ddl;

/// <summary>
/// Adds nhibernate to application.
/// </summary>
public static class NHibernateServiceExtensions
{
    public static IServiceCollection AddNHibernate(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection(nameof(NHibernateExtendedConfig)).Get<NHibernateExtendedConfig>()!;
        services.AddSingleton(databaseSettings);

        var configService = new NHibernateConfigurationService();
        var nhibernateConfig = configService.NHibernateConfiguration(databaseSettings);

        var sessionFactory = nhibernateConfig.BuildSessionFactory();
        services.AddSingleton(sessionFactory);
        services.AddScoped(provider => provider.GetRequiredService<ISessionFactory>().OpenSession());

        return services;
    }
}
