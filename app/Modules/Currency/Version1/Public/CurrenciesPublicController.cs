using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.Currency.Version1.Public;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Currencies")]
public class CurrenciesPublicController(ICurrencyPublicContract currencyPublicProvider) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.PublicCurrenciesRead)]
	public async Task<IEnumerable<CurrencyPublicPortable>> Get(CancellationToken cancellationToken = default) {
		return await currencyPublicProvider.Currencies(cancellationToken);
	}
}