using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.Modules.BankEnterprise.Version1.Protected;

[ApiController]
[Route(ControllerUrl)]
public class BankEnterpriseProtectedController(IBankEnterpriseProtectedContract bankEnterpriseProtectedProvider) : ControllerBase
{
	public const string ControllerUrl = $"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/BankEnterprises";

	[HttpGet]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<PagedOutput<BankEnterpriseProtectedPortable>> Get([FromQuery] BankEnterpriseProtectedFilter filter, [FromQuery] PagedInput sortPagination, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.PagedAsync(filter, sortPagination, cancellationToken);
	}

	[HttpPost]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> Post(BankEnterpriseProtectedParam input, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.PersistAsync(input, cancellationToken);
	}

	[HttpGet("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<BankEnterpriseProtectedPortable?> ByLocalID([FromRoute] long id, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.GetByIdAsync(id, cancellationToken);
	}

	[HttpGet("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseRead)]
	public async Task<BankEnterpriseProtectedPortable?> ByGlobalID([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.GetByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete("{id:long}")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> DeleteOne(long id, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByIdAsync(id, cancellationToken);
	}

	[HttpDelete("{globalId:guid}")]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<BankEnterpriseProtectedPortable> DeleteOne([FromRoute] Guid globalId, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByGlobalIdAsync(globalId, cancellationToken);
	}

	[HttpDelete]
	[AuthorizationPermission(Permissions.ProtectedBankEnterpriseWrite)]
	public async Task<string[]> DeleteMany([FromQuery] string[] ids, CancellationToken cancellationToken = default) {
		return await bankEnterpriseProtectedProvider.DeleteByIDs(ids, cancellationToken);
	}
}