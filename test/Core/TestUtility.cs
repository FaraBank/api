using NHibernate;
using NHibernate.Cfg;
using NHibernate.Connection;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Extensions;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.ClientPlatform;
using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Modules.Platform;
using No1.FaraBank.Api.Modules.Transaction;
using Npgsql;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace test.Core;

internal static class TestUtility
{
	private const string DdlUserName = "fab_ddl_fw";

	private const ResetSterategies ResetSterategy = ResetSterategies.Recreate;

	private enum ResetSterategies
	{
		Delete,
		Recreate,
	}

	// Builds the schema before the web host starts, since app startup already queries mapped tables.
	public static void CreateSchema(string connectionString) {
		RecreateSchema(NHibernateServiceExtensions.NHibernateConfiguration(new NHibernateExtendedConfig(connectionString, string.Empty, false, false, false, false)));
	}

	public static HttpRequestMessage WithTestName(this HttpRequestMessage request, [CallerMemberName] string testName = "") {
		request.Headers.Add("X-TEST", testName);
		return request;
	}

	public static void VerifyTextsAreEqual(string expected, string actual) {
		Assert.True(expected == actual, $"↓expected↓\n{expected}\n{actual}\n↑actual↑");
	}

	public static T Out<T>(T val, out T var)
		where T : notnull {
		var = val;
		return val;
	}

	public static T Out<T>(out T var, T val)
		where T : notnull {
		var = val;
		return val;
	}

	public static async Task ResetAsync(Nession session) {
#pragma warning disable CS0162 // Unreachable code detected
		ArgumentNullException.ThrowIfNull(session);
		await ReleaseSessionAsync(session);
		switch (ResetSterategy) {
			case ResetSterategies.Delete:
				await DeleteAsync(session);
				break;
			case ResetSterategies.Recreate:
				RecreateSchema();
				break;
		}
#pragma warning restore CS0162 // Unreachable code detected

		await SeedAsync(session);
	}

	private static async Task ReleaseSessionAsync(Nession session) {
		ITransaction? transaction = session.GetCurrentTransaction();
		if (transaction is { IsActive: true }) {
			await transaction.RollbackAsync();
		}

		session.Clear();
	}

	private static void RecreateSchema() {
		RecreateSchema(NHibernateServiceExtensions.BuiltConfiguration ?? throw new InvalidOperationException("NHibernate configuration is not initialized."));
	}

	private static void RecreateSchema(Configuration configuration) {
		Dictionary<string, string> properties = new(configuration.Properties);
		if (!properties.TryGetValue(NHibernate.Cfg.Environment.ConnectionString, out string? connectionString) || string.IsNullOrWhiteSpace(connectionString)) {
			throw new InvalidOperationException("NHibernate configuration has no connection string.");
		}

		properties[NHibernate.Cfg.Environment.ConnectionString] = DdlConnectionString(connectionString);

		// Drop ignores missing objects. Schema update then creates tables, indexes, and foreign keys.
		new SchemaExport(configuration, properties).Drop(false, true);

		using IConnectionProvider provider = ConnectionProviderFactory.NewConnectionProvider(properties);
		using DbConnection connection = provider.GetConnection();
		EnsureMappedTablesDropped(connection, configuration);
		Execute(connection, "DROP SEQUENCE IF EXISTS id CASCADE");
		Execute(connection, "CREATE SEQUENCE id START WITH 1000 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1");

		SchemaUpdate update = new(configuration, properties);
		update.Execute(false, true);
		if (update.Exceptions.Count > 0) {
			throw new AggregateException("NHibernate schema update failed.", update.Exceptions);
		}

		Execute(connection, "GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO fab_dml");
		Execute(connection, "GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO fab_dml");
	}

	private static void EnsureMappedTablesDropped(DbConnection connection, Configuration configuration) {
		string[] tables = configuration.ClassMappings
			.Select(mapping => mapping.Table.Name)
			.Distinct(StringComparer.Ordinal)
			.ToArray();

		using DbCommand command = connection.CreateCommand();
		command.CommandText = "SELECT to_regclass(@name) IS NOT NULL";
		DbParameter parameter = command.CreateParameter();
		parameter.ParameterName = "name";
		command.Parameters.Add(parameter);

		List<string> remaining = [];
		foreach (string table in tables) {
			parameter.Value = "public." + table;
			if (command.ExecuteScalar() is true) {
				remaining.Add(table);
			}
		}

		if (remaining.Count > 0) {
			throw new InvalidOperationException($"Schema drop left tables in place: {string.Join(", ", remaining)}");
		}
	}

	[SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Schema statements are fixed DDL owned by this reset, not caller input.")]
	private static void Execute(DbConnection connection, string sql) {
		using DbCommand command = connection.CreateCommand();
		command.CommandText = sql;
		command.ExecuteNonQuery();
	}

	private static string DdlConnectionString(string connectionString) {
		NpgsqlConnectionStringBuilder builder = new(connectionString) {
			Username = DdlUserName,
		};
		return builder.ConnectionString;
	}

	private static async Task SeedAsync(Nession session) {
		CurrencyEntity[] currencies = [
			new() { Key = "IRR", Flag = "🇮🇷", Symbol = "﷼", OrderIndex = 1 },
			new() { Key = "USD", Flag = "🇺🇸", Symbol = "$", OrderIndex = 2 },
			new() { Key = "EUR", Flag = "🇪🇺", Symbol = "€", OrderIndex = 3 },
			new() { Key = "GBP", Flag = "🇬🇧", Symbol = "£", OrderIndex = 4 },
			new() { Key = "JPY", Flag = "🇯🇵", Symbol = "¥", OrderIndex = 5 },
			new() { Key = "CNY", Flag = "🇨🇳", Symbol = "¥", OrderIndex = 6 },
		];
		foreach (CurrencyEntity currency in currencies) {
			await session.SaveAsync(currency);
		}

		ClientEntity swaggerClient = new() { Name = "Swagger", };
		await session.SaveAsync(swaggerClient);
		ClientVersionEntity swaggerVersion = new() { Client = swaggerClient, VersionNumber = 1, };
		await session.SaveAsync(swaggerVersion);
		EndpointsVersionClientEntity swaggerEndpoint = new() { ClientVersion = swaggerVersion, Version = 1, };
		await session.SaveAsync(swaggerEndpoint);
		await session.FlushAsync();
	}

	private static async Task DeleteAsync(Nession session) {
		await session.DeleteAsync($"from {nameof(TransactionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(BankAccountEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(BankEnterpriseEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientPlatformEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(EndpointsVersionClientEntity)}");
		await session.FlushAsync();
		await session.CreateQuery($"update {nameof(ClientEntity)} set {nameof(ClientEntity.LatestVersion)} = null").ExecuteUpdateAsync();
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientVersionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(PlatformEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FileVersionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FileEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FilePatternEntity)}");
		await session.FlushAsync();
	}
}