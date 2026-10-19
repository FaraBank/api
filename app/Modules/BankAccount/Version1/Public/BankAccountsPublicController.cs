using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;

namespace No1.FaraBank.Api.Modules.BankAccount.Version1.Public;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts")]
public class BankAccountsPublicController(IBankAccountPublicContract bankAccountService) : ControllerBase
{
	[HttpGet]
	[AuthorizationPermission(Permissions.PublicBankAccountRead)]
	[AuthorizationExpression(@"User.Roles.Contains(""Manager"") || (User.Roles.Contains(""Customer"") && @IBankAccountCoreContract.GetAccountOwnerGlobalIdAsync(globalId).Result == User.GlobalID)")]
	[Route("{globalId:guid}")]
	public async Task<BankAccountPublicPortable?> Get([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankAccountService.GetAccountAsync(globalId, cancellationToken);
	}

	[HttpPost]
	[AuthorizationPermission(Permissions.PublicBankAccountWrite)]
	public Task<BankAccountPublicPortable> Post(
		[ScopedParameterExpression(nameof(BankAccountPublicInput.OwnerGlobalID), "User.GlobalID")] BankAccountPublicInput input,
		CancellationToken cancellationToken = default
	) {
		return bankAccountService.PersistAsync(input, cancellationToken);
	}
}