using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;
using System.Configuration;

namespace No1.FaraBank.Api.Services.Security.Authorization;

public class AuthorizationRoleService(AuthorizationRoleRepo repo) : IAuthorizationRoleContract
{
	async Task<bool> IModelServiceContract.AnyAsync(CancellationToken cancellationToken) => await repo.AnyAsync(cancellationToken);

	async Task<AuthorizationRoleEntity> IAuthorizationRoleContract.EnsureCreatedAsync(string name, CancellationToken cancellationToken) {
		if (name.IsUseless()) {
			throw new ConfigurationErrorsException("Role's name is null or empty.");
		}

		var current = await repo.GetByNameAsync(name, cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRoleEntity { Name = name };
		await repo.PersistAsync(current, cancellationToken);

		return current;
	}
}