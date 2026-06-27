using Microsoft.AspNetCore.Authorization;
using No1.Commons.Utility;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Data.Repos.Security;
using No1.FaraBank.Api.Models.Security;
using System.Configuration;

namespace No1.FaraBank.Api.Services.Security.Authorization;

public class AuthorizationRequirementService(AuthorizationRequirementRepo repo) : IAuthorizationRequirementContract
{
	async Task<bool> IModelServiceContract.AnyAsync(CancellationToken cancellationToken) => await repo.AnyAsync(cancellationToken);

	async Task<AuthorizationRequirementEntity> IAuthorizationRequirementContract.EnsureCreatedAsync(AuthorizationRequirementEntry requirement, CancellationToken cancellationToken) {
		if (requirement.Name.IsUseless()) {
			throw new ConfigurationErrorsException("Value of `Name` in settings is null or empty.");
		}

		if (requirement.Class.IsUseless()) {
			throw new ConfigurationErrorsException($"Value of `Class` in SecurityRequirementEntry `{requirement.Name}` is null or empty.");
		}

		var @class = TypeUtility.ResolveType(requirement.Class) ?? throw new ConfigurationErrorsException($"Value of `Class` (`{requirement.Class}`) in SecurityRequirementEntry `{requirement.Name}` can not be loaded as a Type.");

		if (!Implements<IAuthorizationRequirement>(@class)) {
			throw new ConfigurationErrorsException($"Value of `Class` (`{requirement.Class}`) in SecurityRequirementEntry `{requirement.Name}` is not `{nameof(IAuthorizationRequirement)}`");
		}

		var current = await repo.GetByNameAsync(requirement.Name, cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRequirementEntity { Name = requirement.Name, Class = @class, Data = requirement.Data };
		await repo.PersistAsync(current, cancellationToken);

		return current;
	}

	private static bool Implements<T>(Type type) {
		return type.IsClass && !type.IsAbstract && !type.IsInterface && type.GetInterface(typeof(T).FullName!).HasValue();
	}
}