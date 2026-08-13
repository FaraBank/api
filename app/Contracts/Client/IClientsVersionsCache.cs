using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Modules.ClientVersion;

namespace No1.FaraBank.Api.Contracts.Client;

public interface IClientsVersionsCache : ISingleton
{
	ClientVersionProtected? GetCached(string clientVersionKey);

	void ClearCache();

	int CacheCount();
}