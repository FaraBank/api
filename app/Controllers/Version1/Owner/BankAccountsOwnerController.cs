using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Portables.Owner;
using No1.FaraBank.Api.Services.Security.Authz;

namespace No1.FaraBank.Api.Controllers.Version1.Owner;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Owner.Prefix}/BankAccounts")]
public class BankAccountsOwnerController(IBankAccountContract bankAccountService, ILoggedInUserContract loggedInUser) : ControllerBase
{
	[HttpGet]
	[Authorize(Policy = "BankAccount.Public.Read")]
	public IEnumerable<BankAccountOwnerPortable> Get() {
		return [];
	}

	[HttpGet]
	[AuthorizationExpression("@IBankAccountContract.GetAccountOwnerGlobalIdAsync($id).Result == User.GlobalID")]
	[Route("{id}")]
	public BankAccountOwnerPortable? Get([FromRoute] long id) => null;

	[HttpPost]
	[Authorize(Policy = "BankAccount.Public.Write")]
	public Task<BankAccountOwnerPortable> Post(BankAccountOwnerInput input, CancellationToken cancellationToken = default) {
		return bankAccountService.PersistAsync(loggedInUser.GetLoggedInUser()!.GlobalID, input, cancellationToken);
	}
}