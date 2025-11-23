using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Mapping.ByCode;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Repos.Conventions;
using No1.FaraBank.Api.Repos.Shared;
using No1.NHibernateNodaTime;

namespace No1.FaraBank.Api.Config
{
    /// <summary>
    /// 
    /// </summary>
    public class NHibernateConfigurationService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="databaseConfig"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public Configuration NHibernateConfiguration(NHibernateExtendedConfig databaseConfig)
        {
            var configuration = new Configuration();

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
                .Mappings(m => { MapEntities(m, databaseConfig.MappingsExportFolder); });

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
            Directory.CreateDirectory("hbm");
            var autoMappingsContainer = m.AutoMappings.Add(autoPersistenceModel);
            if (!string.IsNullOrWhiteSpace(mappingsExportFolder))
            {
                Directory.CreateDirectory(mappingsExportFolder);
                autoMappingsContainer.ExportTo(mappingsExportFolder);
            }
        }
    }
}
