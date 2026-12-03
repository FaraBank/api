using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Modules.Currency;

public interface ICurrencyPublicContract : IContract
{
	Task<IEnumerable<CurrencyPublicPortable>> Currencies(CancellationToken cancellationToken = default);
}