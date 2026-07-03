using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Protected;

namespace No1.FaraBank.Api.Controllers.Version1.Protected;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/BankEnterprises")]
public class BankEnterpriseProtectedController(IBankEnterpriseContract bankOfficialContract) : ControllerBase
{
	[HttpGet]
	[Authorize(Policy = "BankEnterprise.View")]
	public async Task<Paged<BankEnterpriseManagerPortable>> Get(Pagination<BankEnterpriseEntity> pagination) {
		ArgumentNullException.ThrowIfNull(pagination);
		return await bankOfficialContract.PagedAsync(pagination);
	}

	[HttpPost]
	[Authorize(Policy = "BankEnterprise.Write")]
	public async Task<BankEnterpriseManagerPortable> Post(BankEnterpriseManagerInput input, CancellationToken cancellationToken = default) {
		return await bankOfficialContract.PersistAsync(input, cancellationToken);
	}
}