using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Portables.Owner;

namespace No1.FaraBank.Api.Controllers.Owner;

[ApiController]
[Route("[controller]")]
public class BankAccountsOwnerController(IBankAccountContract bankAccountService, ILoggedInUserContract loggedInUserContract) : ControllerBase
{
	[HttpGet]
	[Authorize(Roles = "owner")]
	public IEnumerable<BankAccountOwnerPortable> Get()
	{
		return [];
	}

	[Authorize(Roles = "owner")]
	[HttpPost]
	public Task<BankAccountOwnerPortable> Post(BankAccountOwnerInput input, CancellationToken cancellationToken = default)
	{
		return bankAccountService.Persist(loggedInUserContract.GetLoggedInUser()!.ID, input, cancellationToken);
	}
}