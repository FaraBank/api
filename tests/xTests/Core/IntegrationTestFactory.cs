using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.FaraBank.Api;
using No1.FaraBank.TestsCommons;
using Testcontainers.Keycloak;
using Testcontainers.PostgreSql;

namespace xTests.Core;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder("postgres:17")
			.WithDatabase("testdb")
			.WithUsername("postgres")
			.WithPassword("postgres")
			.WithCleanUp(true)
			.Build();

	private readonly KeycloakContainer kcContainer = new KeycloakBuilder("quay.io/keycloak/keycloak:23.0")
			.WithRealm("../../../../../kc/import/fb-realm.json")
			.Build();

	public string KcUrl() => kcContainer.GetBaseAddress();

	async Task IAsyncLifetime.InitializeAsync() {
		await kcContainer.StartAsync();
		await dbContainer.StartAsync();
		await SharedTestUtility.RunFlywayMigrationsAsync(dbContainer.GetConnectionString());
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		builder.UseEnvironment("Xest");
		builder.UseSetting("NHibernateExtendedConfig:ConnectionString", dbContainer.GetConnectionString());
		builder.UseSetting("AuthenticationExtendedConfig:PublicUrl", $"{kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting("AuthenticationExtendedConfig:PrivateUrl", $"{kcContainer.GetBaseAddress()}realms/fb");
		builder.UseSetting("AuthenticationExtendedConfig:HealthUrl", $"{kcContainer.GetBaseAddress()}health/ready");
	}

	async Task IAsyncLifetime.DisposeAsync() {
		await dbContainer.StopAsync();
		await kcContainer.StopAsync();
	}
}