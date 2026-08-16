using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Contracts;

public interface IAuthorizationCache : ISingleton
{
	void ClearCache();

	Task<string[]?> GetRolesAsync(Permissions permission);
}