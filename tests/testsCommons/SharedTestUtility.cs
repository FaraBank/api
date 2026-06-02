using DotNet.Testcontainers.Builders;

namespace No1.FaraBank.TestsCommons;

public static class SharedTestUtility
{
    public static async Task RunFlywayMigrationsAsync(string dbUrl)
    {
        // Path to your Flyway migration scripts (adjust accordingly)
        var migrationPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..", "db", "flyway", "migrations"));
        if (Path.Exists(migrationPath))
        {
            Console.WriteLine($"Flyway migration path: `{migrationPath}`");
            foreach (var migration in Directory.GetFiles(migrationPath))
            {
                Console.WriteLine($"Flyway migration `{migration}` found");
            }
        }
        else
        {
            throw new TestSetupException($"Flyway migration path `{migrationPath}` can't be found.");
        }

        var flywayContainer = new ContainerBuilder("flyway/flyway:11-alpine")
            .WithBindMount(migrationPath, "/flyway/sql")
            .WithCommand("migrate")
            .WithEnvironment("FLYWAY_URL", dbUrl)
            .WithEnvironment("FLYWAY_USER", "postgres")
            .WithEnvironment("FLYWAY_PASSWORD", "postgres")
            .WithEnvironment("FLYWAY_SCHEMAS", "public")
            .WithEnvironment("FLYWAY_BASELINE_ON_MIGRATE", "true")
            .WithCleanUp(true)
            .Build();

        await flywayContainer.StartAsync();
        await flywayContainer.DisposeAsync();
    }
}