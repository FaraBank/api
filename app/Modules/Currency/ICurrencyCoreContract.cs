namespace No1.FaraBank.Api.Modules.Currency;

public interface ICurrencyCoreContract
{
	Task<CurrencyEntity?> ByKeyAsync(string currency, CancellationToken cancellationToken = default);
}