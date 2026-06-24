using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRequirementContract : IModelServiceContract
{
	Task<AuthorizationRequirementEntity> EnsureCreatedAsync(SecurityRequirementEntry requirement, CancellationToken cancellationToken);
}