using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.Currency;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Currencies")]
[Tags("CurrenciesVersion1Public")]
public class CurrenciesVersion1PublicController(ICurrencyPublicContract currencyPublicProvider) : ControllerBase
{
	[HttpGet]
	[SwaggerOperation(OperationId = "ListCurrencies")]
	[AuthorizationPermission(Permissions.PublicCurrenciesRead)]
	public async Task<IEnumerable<CurrencyPublicPortable>> Get(CancellationToken cancellationToken = default) {
		return await currencyPublicProvider.Currencies(cancellationToken);
	}
}