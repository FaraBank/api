using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Tool.hbm2ddl;
using No1.FaraBank.Api.Config;
using No1.FaraBank.TestsCommons;
using Npgsql;
using Respawn;
using Respawn.Graph;
using Testcontainers.PostgreSql;

namespace tests.E2E;

// Runs once for the entire test assembly
[SetUpFixture]
public class TestContainerSetup
{
    public static PostgreSqlContainer? Postgres { get; private set; }

    public static ISessionFactory? SessionFactory { get; private set; }

    public static Respawner? Respawner { get; private set; }

    [OneTimeSetUp]
    public async Task StartContainer()
    {
        Postgres = new PostgreSqlBuilder("postgres:16")
            .WithImage("postgres:16-alpine")
            .WithDatabase("testdb")
            .WithUsername("test")
            .WithPassword("test")
            .WithCleanUp(true)          // remove container after tests
            .Build();

        await Postgres.StartAsync();
        await SharedTestUtility.RunFlywayMigrationsAsync(Postgres.GetConnectionString());

        SessionFactory = BuildSessionFactory(Postgres.GetConnectionString());
        await using var conn = new NpgsqlConnection(Postgres.GetConnectionString());
        await conn.OpenAsync();

        Respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"],
            TablesToIgnore = [new Table("schema_migrations")]
        });
    }

    [OneTimeTearDown]
    public async Task StopContainer()
    {
        SessionFactory?.Dispose();
        await Postgres!.DisposeAsync();
    }

    private static ISessionFactory BuildSessionFactory(string connectionString)
    {
        // Configure NHibernate with AutoMapping and InstantCompositeUserType
        var nhCfg = Fluently.Configure()
            .Database(PostgreSQLConfiguration.Standard
                .ConnectionString(Postgres!.GetConnectionString())
                .ShowSql()
                .FormatSql()
            )
            .Mappings(m => NHibernateServiceExtensions.AutoMapModel(m))
            .ExposeConfiguration(cfg =>
            {
                cfg.Properties[NHibernate.Cfg.Environment.PropertyUseReflectionOptimizer] = "false";
                // Create schema
                new SchemaExport(cfg).Create(true, true);
            })
            .BuildConfiguration();

        return nhCfg.BuildSessionFactory();
    }
}