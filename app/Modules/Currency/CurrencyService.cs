using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.Currency;

public class CurrencyService(NHSession session) : ModelServiceBase<CurrencyEntity>(session), ICurrencyContract
{
}