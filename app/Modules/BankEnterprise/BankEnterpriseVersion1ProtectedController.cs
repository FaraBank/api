using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

[ApiController]
[Route(ControllerUrl)]
[Tags("BankEnterpriseVersion1Protected")]
public class BankEnterpriseVersion1ProtectedController(IBankEnterpriseProtectedContract bankEnterpriseProtectedProvider) : ControllerBase
{
	public const string ControllerUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/BankEnterprises";

	[HttpGet]
	[SwaggerOperation(OperationId = "ListBankEnterprises")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<PagedOutput<BankEnterpriseProtectedPortable>> Get([FromQuery] BankEnterpriseProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpPost]
	[SwaggerOperation(OperationId = "PersistBankEnterprise")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> Post(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.PersistAsync(input, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[SwaggerOperation(OperationId = "GetBankEnterpriseById")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<BankEnterpriseProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}")]
	[SwaggerOperation(OperationId = "GetBankEnterpriseByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<BankEnterpriseProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[SwaggerOperation(OperationId = "DeleteBankEnterpriseById")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[SwaggerOperation(OperationId = "DeleteBankEnterpriseByGlobalId")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[SwaggerOperation(OperationId = "DeleteBankEnterprises")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByIDs(ids, cancellationToken);
	}
}