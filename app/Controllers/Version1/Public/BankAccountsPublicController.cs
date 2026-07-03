using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Portables.Public;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Controllers.Version1.Public;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts")]
public class BankAccountsPublicController(IBankAccountContract bankAccountService, ILoggedInUserContract loggedInUser) : ControllerBase
{
	[HttpGet]
	[Authorize(Policy = "BankAccount.Public.Read")]
	public IEnumerable<BankAccountOwnerPortable> Get() {
		return [];
	}

	[HttpGet]
	[AuthorizationPermission("BankAccount.Public.Read")]
	[AuthorizationExpression(@"User.Roles.Contains(""Manager"") || (User.Roles.Contains(""Customer"") && @IBankAccountContract.GetAccountOwnerGlobalIdAsync($id).Result != User.GlobalID)")]
	[Route("{id}")]
	public BankAccountOwnerPortable? Get([FromRoute] long id) => null;

	[HttpPost]
	[Authorize(Policy = "BankAccount.Public.Write")]
	public Task<BankAccountOwnerPortable> Post(BankAccountOwnerInput input, CancellationToken cancellationToken = default) {
		return bankAccountService.PersistAsync(loggedInUser.GetLoggedInUser()!.GlobalID, input, cancellationToken);
	}
}