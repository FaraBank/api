using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.FaraBank.Api;
using No1.FaraBank.TestsCommons;
using Testcontainers.PostgreSql;

namespace xTests;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17")
            .WithDatabase("testdb")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithCleanUp(true)
            .Build();

    public string ConnectionString => _dbContainer.GetConnectionString();

    async Task IAsyncLifetime.InitializeAsync()
    {
        await _dbContainer.StartAsync();
        await SharedTestUtility.RunFlywayMigrationsAsync(_dbContainer.GetConnectionString());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Xest");
        builder.UseSetting("NHibernateExtendedConfig:ConnectionString", _dbContainer.GetConnectionString());
    }

    Task IAsyncLifetime.DisposeAsync()
    {
        return Task.CompletedTask;
    }
}