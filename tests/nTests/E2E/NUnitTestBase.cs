using NHibernate;
using Npgsql;

namespace tests.E2E;

[TestFixture]
public abstract class NUnitTestBase
{
    protected ISession? Session;
    protected ITransaction? Transaction;

    [SetUp]
    public void OpenSession()
    {
        Session = TestContainerSetup.SessionFactory!.OpenSession();
        Transaction = Session.BeginTransaction();
    }

    [TearDown]
    public async Task ResetDatabase()
    {
        Transaction.Dispose();
        Session.Close();
        Session.Dispose();

        await using var conn = new NpgsqlConnection(TestContainerSetup.Postgres!.GetConnectionString());
        await conn.OpenAsync();
        await TestContainerSetup.Respawner!.ResetAsync(conn);
    }
}