using NHibernate;

namespace test.Core;

/// <summary>
/// Fixture that wraps tests in database transactions and rolls back after each test.
/// This ensures data isolation and prevents side effects between tests.
/// </summary>
public sealed class TransactionFixture(IntegrationTestFactory factory) : IAsyncLifetime
{
	private ISession? session;
	private ITransaction? transaction;

	async Task IAsyncLifetime.InitializeAsync() {
		// Get the session factory from the DI container
		var sessionFactory = factory.Services.GetService(typeof(ISessionFactory)) as ISessionFactory
			?? throw new TestSetupException("ISessionFactory not found in DI container");

		// Create a new session and begin a transaction
		this.session = sessionFactory.OpenSession();
		this.transaction = this.session.BeginTransaction();

		// Ensure we have an active transaction
		if (this.transaction == null || !this.transaction.IsActive) {
			throw new TestSetupException("Failed to begin database transaction");
		}

		await Task.CompletedTask.ConfigureAwait(false);
	}

	async Task IAsyncLifetime.DisposeAsync() {
		// Rollback the transaction to undo all changes
		if (this.transaction is { IsActive: true }) {
			await this.transaction.RollbackAsync().ConfigureAwait(false);
		}

		this.transaction?.Dispose();

		// Close the session
		if (this.session != null) {
			this.session.Close();
			this.session.Dispose();
		}

		await Task.CompletedTask.ConfigureAwait(false);
	}
}