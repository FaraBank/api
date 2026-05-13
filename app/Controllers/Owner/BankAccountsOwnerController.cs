using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Owner;
using No1.FaraBank.Api.Repos;
using No1.FaraBank.Api.Repos.Shared;
using No1.FaraBank.Api.Services;

namespace No1.FaraBank.Api.Controllers.Owner;

[ApiController]
[Route("[controller]")]
public class BankAccountsOwnerController(IBankAccountContract bankAccountService) : ControllerBase
{
	[HttpGet]
	[Authorize(Roles = "owner")]
	public IEnumerable<BankAccountOwnerPortable> Get()
	{
		return [];
	}

	[Authorize(Roles = "owner")]
	[HttpPost]
	public BankAccountOwnerPortable Post(BankAccountOwnerInput input)
	{
		return bankAccountService.Persist(input);
	}
}