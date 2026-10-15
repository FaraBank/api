using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using No1.FaraBank.Api.Modules.Currency;
using test.Core;

namespace test.Tests.Services;

[Collection(nameof(IntegrationTestCollectionDefinition))]
public class CurrencyCoreTests(IntegrationTestFactory factory)
{
	[Fact]
	public async Task WhenCurrencyKeyDiffersOnlyByCaseThenReturnThatCurrency() {
		// Arrange
		await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
		ISession session = scope.ServiceProvider.GetRequiredService<ISession>();
		ICurrencyCoreContract service = new CurrencyCoreService(session);
		const string key = "ZZT";
		using ITransaction transaction = session.BeginTransaction();
		await session.SaveAsync(new CurrencyEntity { Key = key, Symbol = "Z", OrderIndex = 900 });
		await session.FlushAsync();

		// Act
		CurrencyEntity? found = await service.ByKeyAsync("zzt");

		// Assert
		Assert.NotNull(found);
		Assert.Equal(key, found.Key);
		Assert.Equal("Z", found.Symbol);

		await transaction.RollbackAsync();
	}

	[Fact]
	public async Task WhenCurrencyKeyDoesNotExistThenReturnNull() {
		// Arrange
		await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
		ISession session = scope.ServiceProvider.GetRequiredService<ISession>();
		ICurrencyCoreContract service = new CurrencyCoreService(session);

		// Act
		CurrencyEntity? found = await service.ByKeyAsync("NO-SUCH-CURRENCY");

		// Assert
		Assert.Null(found);
	}
}