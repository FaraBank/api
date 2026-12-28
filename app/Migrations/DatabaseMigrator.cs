using DbUp;
using DbUp.Builder;
using DbUp.Engine;
using Npgsql;
using System.Diagnostics.CodeAnalysis;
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

	// This login ran the migrations before, so it can own the objects of existing databases.
	private const string PreviousOwner = "fab_ddl_fw";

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

		await TakeOwnershipAsync(connection, cancellationToken);

		HashSet<string> appliedByFlyway = await AppliedByFlywayAsync(connection, cancellationToken);
		if (appliedByFlyway.Count > 0) {
			ThrowIfFailed(Engine(builder.ConnectionString, appliedByFlyway.Contains).MarkAsExecuted());
		}

		DatabaseUpgradeResult result = Engine(builder.ConnectionString, _ => true).PerformUpgrade();
		int applied = 0;
		foreach (SqlScript script in result.Scripts) {
			logger.Information("Applied migration {Script}", script.Name);
			applied++;
		}

		ThrowIfFailed(result);
		logger.Information("Database migrations are up to date. {Applied} applied now", applied);
		return applied;
	}

	private static UpgradeEngine Engine(string connectionString, Func<string, bool> filter) {
		UpgradeEngineBuilder builder = DeployChanges.To
			.PostgresqlDatabase(connectionString)
			.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly(), name => name.EndsWith(".sql", StringComparison.Ordinal) && filter(name))
			.JournalToPostgresqlTable("public", "schemaversions")
			.WithTransactionPerScript()
			.WithExecutionTimeout(TimeSpan.Zero)
			.WithVariablesDisabled() // Scripts contain texts like 'KMP$WEB'.
			.LogToNowhere();
		return builder.Build();
	}

	// Databases that were migrated by Flyway must not run the same files again.
	private static async Task<HashSet<string>> AppliedByFlywayAsync(NpgsqlConnection connection, CancellationToken cancellationToken) {
		HashSet<string> scripts = [];
		await using NpgsqlCommand exists = new("SELECT to_regclass('public.flyway_schema_history') IS NOT NULL", connection);
		if (await exists.ExecuteScalarAsync(cancellationToken) is not true) {
			return scripts;
		}

		await using NpgsqlCommand command = new("SELECT script FROM public.flyway_schema_history WHERE success", connection);
		await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
		while (await reader.ReadAsync(cancellationToken)) {
			scripts.Add(reader.GetString(0));
		}

		return scripts;
	}

	private static void ThrowIfFailed(DatabaseUpgradeResult result) {
		if (!result.Successful) {
			throw new InvalidOperationException($"Database migration `{result.ErrorScript?.Name}` failed.", result.Error);
		}
	}

	// The role can change existing objects only when it owns them.
	[SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Role names come from a constant and from the database, which also quotes them.")]
	private async Task TakeOwnershipAsync(NpgsqlConnection connection, CancellationToken cancellationToken) {
		if (string.IsNullOrWhiteSpace(role) || role == PreviousOwner) {
			return;
		}

		string? reassign;
		await using (NpgsqlCommand find = new("SELECT format('SET ROLE NONE; REASSIGN OWNED BY %I TO %I; RESET ROLE', @previous, @role) WHERE EXISTS (SELECT FROM pg_class WHERE relowner = to_regrole(@previous))", connection)) {
			find.Parameters.AddWithValue("previous", PreviousOwner);
			find.Parameters.AddWithValue("role", role);
			reassign = await find.ExecuteScalarAsync(cancellationToken) as string;
		}

		if (reassign is null) {
			return;
		}

		await using NpgsqlCommand command = new(reassign, connection);
		await command.ExecuteNonQueryAsync(cancellationToken);
		logger.Information("Database objects of {PreviousOwner} belong to {Role} now", PreviousOwner, role);
	}
}