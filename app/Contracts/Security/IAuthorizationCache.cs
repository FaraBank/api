using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationCache : ISingleton
{
	void ClearCache();

	Task<string[]?> GetRolesAsync(string permission);
}