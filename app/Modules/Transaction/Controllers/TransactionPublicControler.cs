using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Expression;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.Transaction.Controllers;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Transactions")]
[ApiController]
public class TransactionPublicControler(ITransactionPublicContract transactionProvider) : ControllerBase
{
	[HttpPost]
	[Consumes("multipart/form-data")]
	[AuthorizationPermission(Permissions.PublicTransactionCreate)]
	[AuthorizationExpression("input.OwnerGlobalID == null")]
	public async Task<TransactionPublicPortable> Persist(
		[FromForm] TransactionCreatePublicInput input
	) {
		return await transactionProvider.CreateAsync(input);
	}
}