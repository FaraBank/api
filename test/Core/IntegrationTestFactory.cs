using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.Commons.Utility;
using No1.FaraBank.Api;
using No1.FaraBank.Api.Config;
using Testcontainers.Keycloak;
using Testcontainers.PostgreSql;

namespace test.Core;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "_")]
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private static readonly INetwork TestContainerNetwork = new NetworkBuilder().Build();

	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder($"postgres:{EnvUtility.GetEnvFileKey("PG_DB_VER")}")
			.WithReuse(true)
			.WithDatabase("testdb")
			.WithUsername("postgres")
			.WithPassword("postgres")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("pg")
			.WithCommand("-c", "log_statement=all", "-c", "log_destination=stderr", "-c", "logging_collector=off")
			.Build();

	private readonly KeycloakContainer kcContainer = new KeycloakBuilder($"quay.io/keycloak/keycloak:{EnvUtility.GetEnvFileKey("KC_VER")}")
			.WithReuse(true)
			.WithRealm("../../../../dc/kc/import/fb-realm.json")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("kc")
			.Build();

	private readonly IContainer swContainer = new ContainerBuilder($"chrislusf/seaweedfs:{EnvUtility.GetEnvFileKey("SW_VER")}")
			.WithReuse(true)
			.WithCommand("server", "-s3")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("sw")
			.WithEnvironment(new Dictionary<string, string>() {
				{ "AWS_ACCESS_KEY_ID", "FILE_S3_KEY" },
				{ "AWS_SECRET_ACCESS_KEY", "SECRET33" },
				{ "S3_BUCKET", "uploads" },
			})
			.WithPortBinding(8333, true) // S3 API
			.WithPortBinding(9333, true) // master
			.WithPortBinding(8080, true) // volume
			.WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(8333))
			.Build();

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "_")]
	public string KcUrl() => this.kcContainer.GetBaseAddress();

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1303:Do not pass literals as localized parameters", Justification = "_")]
	async Task IAsyncLifetime.InitializeAsync() {
		await this.kcContainer.StartAsync().ConfigureAwait(true);
		await this.dbContainer.StartAsync().ConfigureAwait(true);
		await this.swContainer.StartAsync().ConfigureAwait(true);
		await RunFlywayMigrationsAsync().ConfigureAwait(true);
	}

	async Task IAsyncLifetime.DisposeAsync() {
		await this.dbContainer.StopAsync().ConfigureAwait(true);
		await this.kcContainer.StopAsync().ConfigureAwait(true);
		await this.swContainer.StopAsync().ConfigureAwait(true);
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		ArgumentNullException.ThrowIfNull(builder);
		builder.UseEnvironment("test");

		Console.WriteLine($"PG is available at {this.dbContainer.GetConnectionString()}");

		builder.UseSetting($"{nameof(NHibernateExtendedConfig)}:{nameof(NHibernateExtendedConfig.ConnectionString)}", this.dbContainer.GetConnectionString());

		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.PublicUrl)}", $"{this.kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.PrivateUrl)}", $"{this.kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.HealthUrl)}", $"{this.kcContainer.GetBaseAddress()}health/ready");

		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.ServiceUrl)}", $"http://localhost:{this.swContainer.GetMappedPublicPort(8333)}");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.AccessKey)}", "FILE_S3_KEY");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.SecretKey)}", "SECRET33");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.BucketName)}", "uploads");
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
			.WithReuse(true)
			.WithBindMount(migrationPath, "/flyway/sql")
			.WithCommand("migrate")
			.WithEnvironment("FLYWAY_URL", $"jdbc:postgresql://pg:5432/testdb")
			.WithEnvironment("FLYWAY_USER", "postgres")
			.WithEnvironment("FLYWAY_PASSWORD", "postgres")
			.WithEnvironment("FLYWAY_SCHEMAS", "public")
			.WithEnvironment("FLYWAY_BASELINE_ON_MIGRATE", "true")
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