using No1.FaraBank.Api.Modules.ClientVersion;

namespace No1.FaraBank.Api.Modules.Client;

public class ClientsVersionsCache(IClientVersionContract clientVersionProvider) : IClientsVersionsCache
{
	private static readonly Lock Lock = new();

	private readonly Dictionary<string, ClientVersionProtected> cache = [];

	int IClientsVersionsCache.CacheCount() {
		return EnsureCache().Count;
	}

	void IClientsVersionsCache.ClearCache() {
		cache.Clear();
	}

	ClientVersionProtected? IClientsVersionsCache.GetCached(string clientVersionKey) {
		return EnsureCache().TryGetValue(clientVersionKey.ToUpper(), out ClientVersionProtected? found) ? found : null;
	}

	private Dictionary<string, ClientVersionProtected> EnsureCache() {
		if (cache.Count == 0) {
			lock (Lock) {
				if (cache.Count == 0) {
					IEnumerable<ClientVersionEntity> all = clientVersionProvider.AllAsync().Result;
					foreach (ClientVersionEntity item in all) {
						ClientVersionProtected cv = ClientVersionProtected.Create(item);
						cache.Add(item.VersionKey.ToUpper(), cv);
					}
				}
			}
		}

		return cache;
	}
}