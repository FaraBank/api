using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Portables.Manager;

namespace No1.FaraBank.Api.Controllers.Manager;

[ApiController]
[Route("[controller]")]
public class BankOfficialsManagerController(IBankOfficialContract bankOfficialContract) : ControllerBase
{
	[HttpGet]
	[Authorize(Roles = "manager")]
	public IEnumerable<BankOfficialManagerPortable> Get()
	{
		return [];
	}

	[Authorize(Roles = "manager")]
	[HttpPost]
	public async Task<BankOfficialManagerPortable> Post(BankOfficialManagerInput input, CancellationToken cancellationToken = default)
	{
		return await bankOfficialContract.Persist(input, cancellationToken);
	}
}