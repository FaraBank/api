using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.BankEnterprise.Version1.Public;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/BankEnterprises")]
public class BankEnterprisePublicController(IBankEnterprisePublicContract bankEnterprisePublicProvider) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<IEnumerable<BankEnterprisePublicPortable>> Get(CancellationToken cancellationToken = default) {
		return await bankEnterprisePublicProvider.ListAsync(cancellationToken);
	}
}