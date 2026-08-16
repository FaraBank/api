using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.BankEnterprise.Version1.Public;

[ApiController]
[Route(ControllerUrl)]
public class BankEnterprisePublicController(IBankEnterprisePublicContract bankEnterprisePublicProvider) : ControllerBase
{
	public const string ControllerUrl = $"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankEnterprises";

	[HttpGet]
	[AuthorizationPermission(Permissions.PublicBankEnterpriseRead)]
	public async Task<IEnumerable<BankEnterprisePublicPortable>> Get(CancellationToken cancellationToken = default) {
		return await bankEnterprisePublicProvider.ListAsync(cancellationToken);
	}
}