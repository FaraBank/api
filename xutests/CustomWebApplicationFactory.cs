using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using No1.FaraBank.Api;
using Testcontainers.PostgreSql;

namespace xests;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{

	private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17")
			.WithDatabase("testdb")
			.WithUsername("postgres")
			.WithPassword("postgres")
			.WithCleanUp(true)
			.Build();

	public string ConnectionString => _dbContainer.GetConnectionString();

	async Task IAsyncLifetime.InitializeAsync() {
		await _dbContainer.StartAsync();
		await RunFlywayMigrationsAsync();
	}

	private async Task RunFlywayMigrationsAsync() {
		// Path to your Flyway migration scripts (adjust accordingly)
		string migrationPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "YourWebProject", "db", "migration");

		var flywayContainer = new ContainerBuilder("flyway/flyway:11-alpine")
			.WithBindMount(migrationPath, "/flyway/sql")
			.WithCommand("migrate")
			.WithEnvironment("FLYWAY_URL", _dbContainer.GetConnectionString())
			.WithEnvironment("FLYWAY_USER", "postgres")
			.WithEnvironment("FLYWAY_PASSWORD", "postgres")
			.WithEnvironment("FLYWAY_SCHEMAS", "public")
			.WithEnvironment("FLYWAY_BASELINE_ON_MIGRATE", "true")
			.WithCleanUp(true)
			.Build();

		await flywayContainer.StartAsync();
		await flywayContainer.DisposeAsync(); // Stop and remove after migration
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		builder.UseEnvironment("Xest");
		builder.UseSetting("NHibernateExtendedConfig:ConnectionString", _dbContainer.GetConnectionString());
	}
	Task IAsyncLifetime.DisposeAsync() {
		return Task.CompletedTask;
	}
}