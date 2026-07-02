using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Portables.Protected;

namespace No1.FaraBank.Api.Services.Client;

public class ClientsVersionsCache(IClientVersionContract clientVersionProvider) : IClientsVersionsCache
{
	private static readonly Lock Lock = new();

	private readonly Dictionary<string, ClientVersionProtected> cache = [];

	ClientVersionProtected? IClientsVersionsCache.GetCached(string clientVersionKey) {
		if (this.cache.Count == 0) {
			lock (Lock) {
				if (this.cache.Count == 0) {
					var all = clientVersionProvider.AllAsync().Result;
					foreach (var item in all) {
						this.cache.Add(item.VersionKey, ClientVersionProtected.Create(item));
					}
				}
			}
		}

		if (this.cache.TryGetValue(clientVersionKey, out var found)) {
			return found;
		} else {
			return null;
		}
	}
}