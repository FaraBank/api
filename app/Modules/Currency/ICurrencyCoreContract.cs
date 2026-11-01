using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.Currency;

public interface ICurrencyCoreContract : IModelServiceContract<CurrencyEntity>
{
	Task<CurrencyEntity?> ByKeyAsync(string currency, CancellationToken cancellationToken = default);

	Task<IEnumerable<CurrencyEntity>> AllAsync(CancellationToken cancellationToken = default);
}