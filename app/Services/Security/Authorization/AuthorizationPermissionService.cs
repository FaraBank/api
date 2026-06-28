using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;
using System.Configuration;

namespace No1.FaraBank.Api.Services.Security.Authorization;

public class AuthorizationPermissionService(AuthorizationPermissionRepo repo) : IAuthorizationPermissionContract
{
	async Task<bool> IModelServiceContract.AnyAsync(CancellationToken cancellationToken) => await repo.AnyAsync(cancellationToken);

	async Task<AuthorizationPermissionEntity> IAuthorizationPermissionContract.EnsureCreatedAsync(string name, CancellationToken cancellationToken) {
		if (name.IsUseless()) {
			throw new ConfigurationErrorsException("Permission's key is null or empty.");
		}

		var current = await repo.GetByNameAsync(name, cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationPermissionEntity { Name = name };
		await repo.PersistAsync(current, cancellationToken);

		return current;
	}
}