using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Migrations;
using Serilog;

namespace No1.FaraBank.Api.Extensions;

public static class ProgramMigrationExtensions
{
	// Applies pending database migrations. A failure stops the startup.
	public static async Task MigrateDatabase(this WebApplication app) {
		MigrationConfig config = app.Configuration.GetNeededConfig<MigrationConfig>();
		if (!config.Enabled) {
			Log.Logger.Information("Database migrations are disabled");
			return;
		}

		string connectionString = string.IsNullOrWhiteSpace(config.ConnectionString)
			? NHibernateExtendedConfig.Get(app.Configuration).ConnectionString
			: config.ConnectionString;
		await new DatabaseMigrator(connectionString, config.Role, Log.Logger).MigrateAsync(Migration.LoadAll());
	}
}