using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.Transaction;

[Route($"{VersionedAudiencedEndpoint.Version1Public.Prefix}/Transactions")]
[ApiController]
[Tags("TransactionVersion1Public")]
public class TransactionVersion1PublicController(ITransactionPublicContract transactionProvider) : ControllerBase
{
	[HttpPost]
	[SwaggerOperation(OperationId = "CreateTransaction")]
	[AuthorizationPermission(Permissions.PublicTransactionCreate)]
	public async Task<TransactionPublicPortable> Create(
		[FromForm] TransactionCreatePublicInput input,
		CancellationToken cancellationToken = default
	) {
		return await transactionProvider.CreateAsync(input, cancellationToken);
	}
}