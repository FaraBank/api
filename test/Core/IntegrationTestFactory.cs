using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.Commons.Utility;
using No1.FaraBank.Api;
using No1.FaraBank.Api.Config;
using Npgsql;
using Testcontainers.Keycloak;
using Testcontainers.PostgreSql;

namespace test.Core;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "_")]
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private static readonly INetwork TestContainerNetwork = new NetworkBuilder().Build();

	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder("ghcr.io/farabank/pgxdb:dev")
			.WithDatabase("testdb")
			.WithUsername("postgres")
			.WithPassword("postgres")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("pgdb")
			.WithCommand("-c", "log_statement=all", "-c", "log_destination=stderr", "-c", "logging_collector=off")
			.WithWaitStrategy(Wait.ForUnixContainer().UntilCommandIsCompleted("pg_isready -U postgres"))
			.Build();

	[System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1118:Parameter should not span multiple lines", Justification = "<>")]
	private readonly KeycloakContainer kcContainer = new KeycloakBuilder("ghcr.io/farabank/kcxkc:dev")
			.WithNetwork(TestContainerNetwork)
			.WithNetworkAliases("kc")
			.WithOutputConsumer(Consume.RedirectStdoutAndStderrToConsole())
			.Build();

	private readonly IContainer swContainer = new ContainerBuilder($"chrislusf/seaweedfs:{EnvUtility.GetEnvFileKey("SW_VER")}")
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
		await TestContainerNetwork.CreateAsync().ConfigureAwait(true);

		await this.dbContainer.StartAsync().ConfigureAwait(true);
		await WaitUntilPostgresReady().ConfigureAwait(true);

		await this.kcContainer.StartAsync().ConfigureAwait(true);
		await this.swContainer.StartAsync().ConfigureAwait(true);
	}

	async Task IAsyncLifetime.DisposeAsync() {
		await this.dbContainer.StopAsync().ConfigureAwait(true);
		await this.kcContainer.StopAsync().ConfigureAwait(true);
		await this.swContainer.StopAsync().ConfigureAwait(true);

		await TestContainerNetwork.DeleteAsync().ConfigureAwait(true);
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

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "_")]
	private async Task WaitUntilPostgresReady() {
		var timeout = TimeSpan.FromSeconds(60);
		var started = DateTime.UtcNow;

		while (DateTime.UtcNow - started < timeout) {
			try {
				await using var connection = new NpgsqlConnection(this.dbContainer.GetConnectionString());

				await connection.OpenAsync().ConfigureAwait(true);

				await using var command = new NpgsqlCommand("SELECT 1", connection);
				await command.ExecuteScalarAsync().ConfigureAwait(true);

				return;
			} catch {
				await Task.Delay(500).ConfigureAwait(true);
			}
		}

		throw new TimeoutException("PostgreSQL did not become ready within 60 seconds.");
	}
}