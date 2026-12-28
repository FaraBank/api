using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;
using No1.FaraBank.Api.Services.Security.Scope;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.BankAccount;

[ApiController]
[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/BankAccounts")]
[Tags("BankAccountsVersion1Public")]
public class BankAccountsVersion1PublicController(IBankAccountPublicContract bankAccountService) : ControllerBase
{
	[HttpGet]
	[SwaggerOperation(OperationId = "GetBankAccountByGlobalId")]
	[AuthorizationPermission(Permissions.PublicBankAccountRead)]
	[AuthorizationExpression(@"User.Roles.Contains(""Manager"") || (User.Roles.Contains(""Customer"") && @IBankAccountCoreContract.GetAccountOwnerGlobalIdAsync(globalId).Result == User.GlobalID)")]
	[Route("{globalId:guid}")]
	public async Task<BankAccountPublicPortable?> Get([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankAccountService.GetAccountAsync(globalId, cancellationToken);
	}

	[HttpPost]
	[SwaggerOperation(OperationId = "PersistBankAccount")]
	[AuthorizationPermission(Permissions.PublicBankAccountWrite)]
	public Task<BankAccountPublicPortable> Post(
		[ScopedParameterExpression(nameof(BankAccountPublicInput.OwnerGlobalID), "User.GlobalID")] BankAccountPublicInput input,
		CancellationToken cancellationToken = default
	) {
		return bankAccountService.PersistAsync(input, cancellationToken);
	}
}