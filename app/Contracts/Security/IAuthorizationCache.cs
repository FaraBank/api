using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationCache : ISingleton
{
	void ClearCache();

	Task<string[]?> GetRolesAsync(Permissions permission);
}