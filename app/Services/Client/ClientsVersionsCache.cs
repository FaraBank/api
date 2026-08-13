using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Modules.ClientVersion;

namespace No1.FaraBank.Api.Services.Client;

public class ClientsVersionsCache(IClientVersionContract clientVersionProvider) : IClientsVersionsCache
{
	private static readonly Lock Lock = new();

	private readonly Dictionary<string, ClientVersionProtected> cache = [];

	int IClientsVersionsCache.CacheCount() {
		return this.EnsureCache().Count;
	}

	void IClientsVersionsCache.ClearCache() {
		this.cache.Clear();
	}

	ClientVersionProtected? IClientsVersionsCache.GetCached(string clientVersionKey) {
		return this.EnsureCache().TryGetValue(clientVersionKey.ToUpper(), out var found) ? found : null;
	}

	private Dictionary<string, ClientVersionProtected> EnsureCache() {
		if (this.cache.Count == 0) {
			lock (Lock) {
				if (this.cache.Count == 0) {
					var all = clientVersionProvider.AllAsync().Result;
					foreach (var item in all) {
						var cv = ClientVersionProtected.Create(item);
						this.cache.Add(item.VersionKey.ToUpper(), cv);
					}
				}
			}
		}

		return this.cache;
	}
}