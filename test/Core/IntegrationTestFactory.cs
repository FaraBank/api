using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.Commons.Utility;
using No1.FaraBank.Api;
using Testcontainers.Keycloak;
using Testcontainers.PostgreSql;

namespace test.Core;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "_")]
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private static readonly INetwork TestContainerNetwork = new NetworkBuilder().Build();

	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder($"postgres:{EnvUtility.GetEnvFileKey("PG_DB_VER")}")
			.WithDatabase("testdb")
			.WithUsername("postgres")
			.WithPassword("postgres")
			.WithCleanUp(true)
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("pg")
			.Build();

	private readonly KeycloakContainer kcContainer = new KeycloakBuilder($"quay.io/keycloak/keycloak:{EnvUtility.GetEnvFileKey("KC_VER")}")
			.WithRealm("../../../../dc/kc/import/fb-realm.json")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("kc")
			.Build();

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "_")]
	public string KcUrl() => this.kcContainer.GetBaseAddress();

	async Task IAsyncLifetime.InitializeAsync() {
		await this.kcContainer.StartAsync().ConfigureAwait(true);
		await this.dbContainer.StartAsync().ConfigureAwait(true);
		await RunFlywayMigrationsAsync().ConfigureAwait(true);
	}

	async Task IAsyncLifetime.DisposeAsync() {
		await this.dbContainer.StopAsync().ConfigureAwait(true);
		await this.kcContainer.StopAsync().ConfigureAwait(true);
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		ArgumentNullException.ThrowIfNull(builder);
		builder.UseEnvironment("test");
		builder.UseSetting("NHibernateExtendedConfig:ConnectionString", this.dbContainer.GetConnectionString());
		builder.UseSetting("OAuth2Config:PublicUrl", $"{this.kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting("OAuth2Config:PrivateUrl", $"{this.kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting("OAuth2Config:HealthUrl", $"{this.kcContainer.GetBaseAddress()}health/ready");
	}

	private static async Task RunFlywayMigrationsAsync() {
		// Path to your Flyway migration scripts (adjust accordingly)
		var migrationPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "dc", "fw", "migrations"));
		if (!Path.Exists(migrationPath)) {
			throw new TestSetupException($"Flyway migration path `{migrationPath}` can't be found.");
		}

		Console.WriteLine($"Flyway migration path: `{migrationPath}`");
		foreach (var migration in Directory.GetFiles(migrationPath)) {
			Console.WriteLine($"Flyway migration `{migration}` found.");
		}

		var flywayContainer = new ContainerBuilder($"flyway/flyway:{EnvUtility.GetEnvFileKey("FL_WY_VER")}")
			.WithBindMount(migrationPath, "/flyway/sql")
			.WithCommand("migrate")
			.WithEnvironment("FLYWAY_URL", $"jdbc:postgresql://pg:5432/testdb")
			.WithEnvironment("FLYWAY_USER", "postgres")
			.WithEnvironment("FLYWAY_PASSWORD", "postgres")
			.WithEnvironment("FLYWAY_SCHEMAS", "public")
			.WithEnvironment("FLYWAY_BASELINE_ON_MIGRATE", "true")
			.WithCleanUp(true)
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("fw")
			.Build();

		await flywayContainer.StartAsync().ConfigureAwait(true);

		// Wait for container to finish and capture exit code
		var exitCode = await flywayContainer.GetExitCodeAsync().ConfigureAwait(true);

		// Read logs AFTER container has completed
		var logs = await flywayContainer.GetLogsAsync().ConfigureAwait(true);
		Console.WriteLine(logs);

		// Validate migration succeeded
		if (exitCode != 0) {
			throw new TestSetupException($"Flyway migration failed with exit code {exitCode}. Logs:\n{logs}");
		}

		await flywayContainer.DisposeAsync().ConfigureAwait(true);
	}
}