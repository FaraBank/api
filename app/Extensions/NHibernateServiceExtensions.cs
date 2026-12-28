using FluentNHibernate.Automapping;
using FluentNHibernate.Cfg;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Envers.Configuration;
using NHibernate.Envers.Configuration.Attributes;
using NHibernate.Mapping;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Data.Conventions;
using No1.NHibernateNodaTime;

namespace No1.FaraBank.Api.Extensions;

/// <summary>
///     Adds nhibernate to application.
/// </summary>
public static class NHibernateServiceExtensions
{
	private const string AuditSchema = "audit";

	internal static Configuration? BuiltConfiguration { get; private set; }

	public static IServiceCollection AddNHibernate(this IServiceCollection services, IConfiguration configuration) {
		NHibernateExtendedConfig databaseSettings = NHibernateExtendedConfig.Get(configuration);
		services.AddSingleton(databaseSettings);

		Configuration nhibernateConfig = NHibernateConfiguration(databaseSettings);
		BuiltConfiguration = nhibernateConfig;

		// Optionally print generated DDL to the application output without executing it.
		// Enable by setting configuration key "NHibernate:PrintSchema" = true (e.g., in appsettings.Development.json)
		if (databaseSettings.PrintSchema) {
			try {
				SchemaExport schemaExport = new(nhibernateConfig);
				schemaExport.SetDelimiter(";");

				// script: write SQL to stdout, export: don't execute against DB, justDrop: false
				schemaExport.Execute(true, false, false);
			} catch (Exception ex) {
				Console.WriteLine($"Failed to generate schema DDL: {ex}");
			}
		}

		ISessionFactory? sessionFactory = nhibernateConfig.BuildSessionFactory();
		services.AddSingleton(sessionFactory);
		services.AddScoped(provider => provider.GetRequiredService<ISessionFactory>().OpenSession());

		return services;
	}

	public static void UseNHibernate(this WebApplication app) {
		app.UseMiddleware<NHibernateWorkUnitMiddleware>();
	}

	internal static Configuration NHibernateConfiguration(NHibernateExtendedConfig databaseConfig) {
		Configuration nhCfg = new();
		nhCfg.SetNamingStrategy(new SnakeCaseNamingStrategy());

		// Base configuration
		nhCfg.DataBaseIntegration(db => {
			db.ConnectionString = databaseConfig.ConnectionString;
			db.Dialect<PostgreSQL83Dialect>();
			db.Driver<NpgsqlDriver>();
			db.LogFormattedSql = databaseConfig.LogFormattedSql;
			db.LogSqlInConsole = databaseConfig.LogSqlInConsole;
		});

		FluentConfiguration fluentConfig = Fluently
			.Configure(nhCfg)
			.Mappings(m => AutoMapModel(m, databaseConfig.MappingsExportFolder));

		// Build configuration first so Fluent mappings are applied, then integrate Envers
		Configuration? builtCfg = fluentConfig.BuildConfiguration();

		if (databaseConfig.EnableAudit) {
			// Integrate Envers after mappings are available so audit mappings are generated
			builtCfg.SetEnversProperty(ConfigurationKey.StoreDataAtDelete, true);
			builtCfg.SetEnversProperty(ConfigurationKey.DefaultSchema, AuditSchema);
			builtCfg.SetEnversProperty(ConfigurationKey.AuditTableSuffix, "_revisions");
			builtCfg.SetEnversProperty(ConfigurationKey.GlobalWithModifiedFlag, true);
			builtCfg.SetEnversProperty(ConfigurationKey.ModifiedFlagSuffix, "_Modified");
			builtCfg.IntegrateWithEnvers(new AttributeConfiguration());
			NameAuditForeignKeys(builtCfg);
		}

		return builtCfg;
	}

	// Envers has no setting for these names. Foreign keys of entities are named by SnakeCaseForeignKeyConvention.
	private static void NameAuditForeignKeys(Configuration configuration) {
		configuration.BuildMappings();
		foreach (Table table in configuration.ClassMappings.Select(mapping => mapping.Table).Where(table => table.Schema == AuditSchema)) {
			foreach (ForeignKey foreignKey in table.ForeignKeyIterator) {
				foreignKey.Name = $"fk__{table.Name}__{string.Join("__", foreignKey.Columns.Select(column => column.Name))}";
			}
		}
	}

	private static void AutoMapModel(MappingConfiguration m, string? mappingsExportFolder = null) {
		AutoPersistenceModel autoPersistenceModel = AutoMap
				.AssemblyOf<Program>()
				.Where(t => t.Name.EndsWith("Entity"))
				.UseOverridesFromAssemblyOf<Program>()
				.Conventions.AddFromAssemblyOf<NHibernateExtendedConfig>()
				.Conventions.Add<CultureInfoConvention>()
				.Conventions.EnableNodaTime()
			;
		AutoMappingsContainer? autoMappingsContainer = m.AutoMappings.Add(autoPersistenceModel);
		if (!string.IsNullOrWhiteSpace(mappingsExportFolder)) {
			Directory.CreateDirectory(mappingsExportFolder);
			autoMappingsContainer.ExportTo(mappingsExportFolder);
		}
	}
}