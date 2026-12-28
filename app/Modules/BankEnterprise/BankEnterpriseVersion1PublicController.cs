using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

[ApiController]
[Route(ControllerUrl)]
[Tags("BankEnterpriseVersion1Public")]
public class BankEnterpriseVersion1PublicController(IBankEnterprisePublicContract bankEnterprisePublicProvider) : ControllerBase
{
	public const string ControllerUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankEnterprises";

	[HttpGet]
	[SwaggerOperation(OperationId = "ListBankEnterprises")]
	[AuthorizationPermission(Permissions.PublicBankEnterpriseRead)]
	public async Task<IEnumerable<BankEnterprisePublicPortable>> Get(CancellationToken cancellationToken = default) {
		return await bankEnterprisePublicProvider.ListAsync(cancellationToken);
	}
}