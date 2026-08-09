using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/BankEnterprises")]
public class BankEnterpriseProtectedController(IBankEnterpriseContract bankOfficialContract) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<PagedOutput<BankEnterpriseProtectedPortable>> Get(PagedInput pagination) {
		ArgumentNullException.ThrowIfNull(pagination);
		return await bankOfficialContract.PagedAsync(pagination);
	}

	[HttpPost]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> Post(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default) {
		return await bankOfficialContract.PersistAsync(input, cancellationToken);
	}
}