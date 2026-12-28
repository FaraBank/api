using Npgsql;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using ILogger = Serilog.ILogger;

namespace No1.FaraBank.Api.Migrations;

/// <summary>
///     Applies pending migrations and records them in Flyway's own history table,
///     so databases that were migrated by the Flyway image continue where they are.
/// </summary>
internal sealed class DatabaseMigrator(string connectionString, string role, ILogger logger)
{
	// Any fixed number works; it only has to be the same in all API instances.
	private const long LockKey = 0x4641424D4947;

	private const string CreateHistoryTable = """
		CREATE TABLE IF NOT EXISTS public.flyway_schema_history (
			installed_rank INT NOT NULL,
			version VARCHAR(50),
			description VARCHAR(200) NOT NULL,
			type VARCHAR(20) NOT NULL,
			script VARCHAR(1000) NOT NULL,
			checksum INTEGER,
			installed_by VARCHAR(100) NOT NULL,
			installed_on TIMESTAMP NOT NULL DEFAULT now(),
			execution_time INTEGER NOT NULL,
			success BOOLEAN NOT NULL,
			CONSTRAINT flyway_schema_history_pk PRIMARY KEY (installed_rank)
		);
		CREATE INDEX IF NOT EXISTS flyway_schema_history_s_idx ON public.flyway_schema_history (success);
		""";

	private const string InsertHistory = """
		INSERT INTO public.flyway_schema_history
			(installed_rank, version, description, type, script, checksum, installed_by, execution_time, success)
		SELECT COALESCE(MAX(installed_rank), 0) + 1, @version, @description, 'SQL', @script, @checksum, current_user, @execution_time, true
		FROM public.flyway_schema_history
		""";

	internal async Task<int> MigrateAsync(IReadOnlyList<Migration> migrations, CancellationToken cancellationToken = default) {
		// Without pooling, closing the connection also releases the lock and the role.
		NpgsqlConnectionStringBuilder builder = new(connectionString) { Pooling = false, CommandTimeout = 0 };
		await using NpgsqlConnection connection = new(builder.ConnectionString);
		await connection.OpenAsync(cancellationToken);

		await ExecuteAsync(connection, $"SELECT pg_advisory_lock({LockKey})", cancellationToken);
		if (!string.IsNullOrWhiteSpace(role)) {
			await using NpgsqlCommand setRole = new("SELECT set_config('role', @role, false)", connection);
			setRole.Parameters.AddWithValue("role", role);
			await setRole.ExecuteNonQueryAsync(cancellationToken);
		}

		if (!await HistoryExistsAsync(connection, cancellationToken)) {
			await ExecuteAsync(connection, CreateHistoryTable, cancellationToken);
		}

		Dictionary<long, AppliedMigration> applied = await ReadHistoryAsync(connection, cancellationToken);
		List<Migration> pending = FindPending(migrations, applied);
		foreach (Migration migration in pending) {
			await ApplyAsync(connection, migration, cancellationToken);
		}

		logger.Information("Database migrations are up to date. {Applied} applied now, {Existing} applied before", pending.Count, applied.Count);
		return pending.Count;
	}

	private static List<Migration> FindPending(IReadOnlyList<Migration> migrations, Dictionary<long, AppliedMigration> applied) {
		long latest = applied.Count == 0 ? -1 : applied.Keys.Max();
		List<Migration> pending = [];
		foreach (Migration migration in migrations) {
			if (!applied.TryGetValue(migration.Version, out AppliedMigration? existing)) {
				if (migration.Version < latest) {
					throw new InvalidOperationException($"Migration `{migration.Script}` is older than the latest applied version {latest}. Give it a newer version.");
				}

				pending.Add(migration);
			} else if (!existing.Success) {
				throw new InvalidOperationException($"Migration `{migration.Script}` failed before. Repair the database and its flyway_schema_history row first.");
			} else if (existing.Checksum is { } checksum && checksum != migration.Checksum) {
				throw new InvalidOperationException($"Migration `{migration.Script}` changed after it was applied (checksum {checksum} in database, {migration.Checksum} in application). Restore it and add a new migration instead.");
			}
		}

		return pending;
	}

	private static async Task<bool> HistoryExistsAsync(NpgsqlConnection connection, CancellationToken cancellationToken) {
		await using NpgsqlCommand command = new("SELECT to_regclass('public.flyway_schema_history') IS NOT NULL", connection);
		return await command.ExecuteScalarAsync(cancellationToken) is true;
	}

	private static async Task<Dictionary<long, AppliedMigration>> ReadHistoryAsync(NpgsqlConnection connection, CancellationToken cancellationToken) {
		Dictionary<long, AppliedMigration> applied = [];
		await using NpgsqlCommand command = new("SELECT version, checksum, success FROM public.flyway_schema_history WHERE version IS NOT NULL ORDER BY installed_rank", connection);
		await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
		while (await reader.ReadAsync(cancellationToken)) {
			int? checksum = await reader.IsDBNullAsync(1, cancellationToken) ? null : reader.GetInt32(1);
			applied[long.Parse(reader.GetString(0), CultureInfo.InvariantCulture)] = new AppliedMigration(checksum, reader.GetBoolean(2));
		}

		return applied;
	}

	[SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Scripts are embedded in this assembly.")]
	private static async Task ExecuteAsync(NpgsqlConnection connection, string sql, CancellationToken cancellationToken) {
		await using NpgsqlCommand command = new(sql, connection);
		await command.ExecuteNonQueryAsync(cancellationToken);
	}

	private async Task ApplyAsync(NpgsqlConnection connection, Migration migration, CancellationToken cancellationToken) {
		logger.Information("Applying migration {Script}", migration.Script);
		long started = Stopwatch.GetTimestamp();

		// The script and its history row are committed together, or not at all.
		await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);
		await ExecuteAsync(connection, migration.Sql, cancellationToken);

		await using NpgsqlCommand history = new(InsertHistory, connection, transaction);
		history.Parameters.AddWithValue("version", migration.VersionText);
		history.Parameters.AddWithValue("description", migration.Description);
		history.Parameters.AddWithValue("script", migration.Script);
		history.Parameters.AddWithValue("checksum", migration.Checksum);
		history.Parameters.AddWithValue("execution_time", (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds);
		await history.ExecuteNonQueryAsync(cancellationToken);
		await transaction.CommitAsync(cancellationToken);
	}

	private sealed record AppliedMigration(int? Checksum, bool Success);
}