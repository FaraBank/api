using NHibernate;
using NHibernate.Linq;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.Migrations;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.Transaction;
using Npgsql;
using Serilog;
using System.Diagnostics.CodeAnalysis;
using test.Core;

namespace test.Tests;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class MigrationTests(IntegrationTestFactory factory)
{
	private const string Role = "fab_ddl";

	private const string SchemaSql = """
		SELECT string_agg(line, E'\n' ORDER BY line) FROM (
			SELECT concat_ws(' ', table_schema, table_name, column_name, data_type, character_maximum_length, numeric_precision, numeric_scale, is_nullable) AS line
			FROM information_schema.columns WHERE table_schema IN ('public', 'audit') AND table_name <> 'schemaversions'
			UNION ALL
			SELECT concat_ws(' ', conrelid::regclass, CASE contype WHEN 'f' THEN conname END, pg_get_constraintdef(oid))
			FROM pg_constraint WHERE contype IN ('f', 'p', 'u') AND connamespace IN ('public'::regnamespace, 'audit'::regnamespace) AND conrelid <> COALESCE(to_regclass('schemaversions'), 0)
		) lines
		""";

	private static readonly int ScriptsCount = typeof(DatabaseMigrator).Assembly.GetManifestResourceNames().Count(name => name.EndsWith(".sql", StringComparison.Ordinal));

	[Fact]
	public async Task WhenDatabaseIsEmptyThenMigrationsAreAppliedOnce() {
		string connectionString = await CreateDatabase();

		int first = await Migrate(connectionString);
		int second = await Migrate(connectionString);

		Assert.True(ScriptsCount > 0);
		Assert.Equal(ScriptsCount, first);
		Assert.Equal(0, second);
		Assert.Equal(154L, await Scalar(connectionString, "SELECT count(*) FROM currencies c JOIN localized_resources r ON r.entity_global_id = c.global_id"));
		Assert.Equal("AMN#1", await Scalar(connectionString, "SELECT v.version_key FROM clients c JOIN client_versions v ON v.id = c.latest_version_id WHERE c.name = 'AMN'"));
		Assert.Equal(Role, await Scalar(connectionString, "SELECT tableowner::text FROM pg_tables WHERE tablename = 'currencies'"));
	}

	[Fact]
	public async Task WhenInstancesStartTogetherThenMigrationsAreAppliedOnce() {
		string connectionString = await CreateDatabase();

		int[] applied = await Task.WhenAll(Task.Run(() => Migrate(connectionString)), Task.Run(() => Migrate(connectionString)));

		Assert.Equal(ScriptsCount, applied.Sum());
	}

	[Fact]
	public async Task WhenFlywayAppliedMigrationsThenTheyAreNotAppliedAgain() {
		string connectionString = await CreateDatabase();
		await Migrate(connectionString);
		await Scalar(connectionString, "CREATE TABLE flyway_schema_history AS SELECT scriptname AS script, true AS success FROM schemaversions; ALTER TABLE flyway_schema_history OWNER TO fab_ddl; DROP TABLE schemaversions");

		int applied = await Migrate(connectionString);

		Assert.Equal(0, applied);
		Assert.Equal((long)ScriptsCount, await Scalar(connectionString, "SELECT count(*) FROM schemaversions"));
	}

	[Fact]
	public async Task WhenPreviousLoginOwnsObjectsThenMigrationsStillRun() {
		string connectionString = await CreateDatabase();
		await Migrate(connectionString);
		await Scalar(connectionString, "REASSIGN OWNED BY fab_ddl TO fab_ddl_fw; DELETE FROM schemaversions WHERE scriptname LIKE 'V00005%'");

		int applied = await Migrate(connectionString);

		Assert.Equal(1, applied);
		Assert.Equal(0L, await Scalar(connectionString, "SELECT count(*) FROM pg_class WHERE relowner = 'fab_ddl_fw'::regrole"));
	}

	[Theory]
	[InlineData("fab_owner", "SELECT, INSERT, UPDATE, DELETE, TRUNCATE, REFERENCES")]
	[InlineData("fab_ddl", "SELECT, INSERT, UPDATE, DELETE, TRUNCATE, REFERENCES")]
	[InlineData("fab_dml", "SELECT, INSERT, UPDATE, DELETE")]
	public async Task WhenMigratedThenRolesCanUseEveryObject(string role, string privileges) {
		string connectionString = await CreateDatabase();
		await Migrate(connectionString);
		await Scalar(connectionString, "SET ROLE fab_ddl; CREATE TABLE public.later (id serial); CREATE TABLE audit.later (id serial)");

		string sql = $"""
			SELECT string_agg(c.oid::regclass::text, ', ')
			FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace
			WHERE n.nspname IN ('public', 'audit') AND c.relname NOT IN ('schemaversions', 'schemaversions_schemaversionsid_seq')
			AND (NOT has_schema_privilege('{role}', n.oid, 'USAGE')
				OR CASE c.relkind
					WHEN 'S' THEN NOT has_sequence_privilege('{role}', c.oid, 'USAGE')
					WHEN 'r' THEN EXISTS (SELECT FROM unnest(string_to_array('{privileges}', ', ')) p WHERE NOT has_table_privilege('{role}', c.oid, p))
					ELSE false END)
			""";
		Assert.Equal(DBNull.Value, await Scalar(connectionString, sql));
	}

	[Fact]
	public async Task WhenMigratedThenSchemaMatchesEntities() {
		string migrated = await CreateDatabase();
		await Migrate(migrated);
		string mapped = await CreateDatabase();
		await Scalar(mapped, "CREATE SEQUENCE id; CREATE SCHEMA audit");
		SchemaUpdate update = new(NHibernateServiceExtensions.NHibernateConfiguration(new NHibernateExtendedConfig(mapped, string.Empty, false, true, false, false)));
		await update.ExecuteAsync(false, true);
		Assert.Empty(update.Exceptions);

		Assert.Equal(await Scalar(mapped, SchemaSql), await Scalar(migrated, SchemaSql));
	}

	[Fact]
	public async Task WhenAuditedEntityChangesThenRevisionsAreWritten() {
		string connectionString = await CreateDatabase();
		await Migrate(connectionString);
		string api = new NpgsqlConnectionStringBuilder(connectionString) { Options = "-c role=fab_dml" }.ConnectionString;
		using ISessionFactory sessions = NHibernateServiceExtensions.NHibernateConfiguration(new NHibernateExtendedConfig(api, string.Empty, false, true, false, false)).BuildSessionFactory();

		using (ISession session = sessions.OpenSession()) {
			CurrencyEntity currency = await session.Query<CurrencyEntity>().SingleAsync(x => x.Key == "AED");
			TransactionEntity transaction = new() { OwnerGlobalID = Guid.NewGuid(), OriginalCurrency = currency };
			await InTransaction(session, () => session.SaveAsync(transaction));
			await InTransaction(session, () => session.DeleteAsync(transaction));
		}

		Assert.Equal(2L, await Scalar(connectionString, "SELECT count(*) FROM audit.transactions_revisions r JOIN audit.rev_info i ON i.rev = r.rev WHERE r.owner_global_id IS NOT NULL"));
	}

	private static async Task InTransaction(ISession session, Func<Task> action) {
		using ITransaction transaction = session.BeginTransaction();
		await action();
		await transaction.CommitAsync();
	}

	private static Task<int> Migrate(string connectionString) {
		return new DatabaseMigrator(connectionString, Role, Log.Logger).MigrateAsync();
	}

	[SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Statements are fixed texts of this class.")]
	private static async Task<object?> Scalar(string connectionString, string sql) {
		await using NpgsqlConnection connection = new(connectionString);
		await connection.OpenAsync();
		await using NpgsqlCommand command = new(sql, connection);
		return await command.ExecuteScalarAsync();
	}

	private async Task<string> CreateDatabase() {
		string name = $"migration_{Guid.NewGuid():N}";
		await Scalar(factory.AdminConnectionString(), $"CREATE DATABASE {name} OWNER fab_owner");
		string connectionString = new NpgsqlConnectionStringBuilder(factory.AdminConnectionString()) { Database = name, Pooling = false }.ConnectionString;

		// Same rights as in pg.sh of svc-fab.
		await Scalar(connectionString, $"GRANT CONNECT, CREATE ON DATABASE {name} TO fab_ddl; ALTER SCHEMA public OWNER TO fab_owner; GRANT USAGE, CREATE ON SCHEMA public TO fab_ddl; GRANT USAGE ON SCHEMA public TO fab_dml");
		return connectionString;
	}
}