using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationPermissionContract : IModelServiceContract
{
	Task<AuthorizationPermissionEntity> EnsureCreatedAsync(string name, CancellationToken cancellationToken);
}