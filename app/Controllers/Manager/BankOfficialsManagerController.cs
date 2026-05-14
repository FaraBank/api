using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Manager;

namespace No1.FaraBank.Api.Controllers.Manager;

[ApiController]
[Route("[controller]")]
public class BankOfficialsManagerController(IBankOfficialContract bankOfficialContract) : ControllerBase
{
	[HttpGet]
	[Authorize(Roles = "manager")]
	public async Task<Paged<BankOfficialManagerPortable>> Get(Pagination<BankOfficialEntity> pagination)
	{
		ArgumentNullException.ThrowIfNull(pagination);
		return await bankOfficialContract.PagedAsync(pagination);
	}

	[Authorize(Roles = "manager")]
	[HttpPost]
	public async Task<BankOfficialManagerPortable> Post(BankOfficialManagerInput input, CancellationToken cancellationToken = default)
	{
		return await bankOfficialContract.PersistAsync(input, cancellationToken);
	}
}