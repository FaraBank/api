using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRoleContract : IModelServiceContract
{
	Task<AuthorizationRoleEntity> EnsureCreatedAsync(string name, CancellationToken cancellationToken = default);
}