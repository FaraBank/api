using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.BankAccount.Version1.Public;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts")]
public class BankAccountsPublicController(IBankAccountContract bankAccountService, ILoggedInUserContract loggedInUser) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.PublicBankAccountRead)]
	[AuthorizationExpression(@"User.Roles.Contains(""Manager"") || (User.Roles.Contains(""Customer"") && @IBankAccountContract.GetAccountOwnerGlobalIdAsync($id).Result != User.GlobalID)")]
	[Route("{id:long}")]
	public BankAccountPublicPortable? Get([FromRoute] long id) {
		return null;
	}

	[HttpPost]
	[AuthorizationPermission(Permissions.PublicBankAccountWrite)]
	public Task<BankAccountPublicPortable> Post(BankAccountOwnerInput input, CancellationToken cancellationToken = default) {
		return bankAccountService.PersistAsync(loggedInUser.GetLoggedInUser()!.GlobalID, input, cancellationToken);
	}
}