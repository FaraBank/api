using DbUp;
using DbUp.Builder;
using DbUp.Engine;
using Npgsql;
using System.Reflection;
using ILogger = Serilog.ILogger;

namespace No1.FaraBank.Api.Migrations;

/// <summary>
///     Applies the SQL files of this folder with DbUp, in the order of their names.
/// </summary>
internal sealed class DatabaseMigrator(string connectionString, string role, ILogger logger)
{
	// Any fixed number works; it only has to be the same in all API instances.
	private const long LockKey = 0x4641424D4947;

	internal async Task<int> MigrateAsync(CancellationToken cancellationToken = default) {
		NpgsqlConnectionStringBuilder builder = new(connectionString) { Pooling = false };
		if (!string.IsNullOrWhiteSpace(role)) {
			builder.Options = $"-c role={role}";
		}

		// DbUp has no lock of its own. Closing this connection releases it.
		await using NpgsqlConnection connection = new(builder.ConnectionString);
		await connection.OpenAsync(cancellationToken);
		await using (NpgsqlCommand command = new($"SELECT pg_advisory_lock({LockKey})", connection) { CommandTimeout = 0 }) {
			await command.ExecuteNonQueryAsync(cancellationToken);
		}

		DatabaseUpgradeResult result = Engine(builder.ConnectionString).PerformUpgrade();
		int applied = 0;
		foreach (SqlScript script in result.Scripts) {
			logger.Information("Applied migration {Script}", script.Name);
			applied++;
		}

		ThrowIfFailed(result);
		logger.Information("Database migrations are up to date. {Applied} applied now", applied);
		return applied;
	}

	private static UpgradeEngine Engine(string connectionString) {
		UpgradeEngineBuilder builder = DeployChanges.To
			.PostgresqlDatabase(connectionString)
			.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly(), name => name.EndsWith(".sql", StringComparison.Ordinal))
			.JournalToPostgresqlTable("public", "schemaversions")
			.WithTransactionPerScript()
			.WithExecutionTimeout(TimeSpan.Zero)
			.WithVariablesDisabled() // Scripts contain texts like 'KMP$WEB'.
			.LogToNowhere();
		return builder.Build();
	}

	private static void ThrowIfFailed(DatabaseUpgradeResult result) {
		if (!result.Successful) {
			throw new InvalidOperationException($"Database migration `{result.ErrorScript?.Name}` failed.", result.Error);
		}
	}
}