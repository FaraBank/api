using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceProtectedService(ILocalizedResourceCoreContract localizedResourceCoreProvider) : ILocalizedResourceProtectedContract
{
	async Task<LocalizedResourceProtectedPortable?> ILocalizedResourceProtectedContract.ByEntityGlobalIdAndKeyAndCurrentCultureAsync(Guid entityGlobalId, string key, CancellationToken cancellationToken) {
		return (await localizedResourceCoreProvider.ByEntityGlobalIdAndKeyAndCurrentCultureAsync(entityGlobalId, key, cancellationToken)).If(LocalizedResourceProtectedPortable.Create);
	}

	async Task<IEnumerable<LocalizedResourceProtectedPortable>> ILocalizedResourceProtectedContract.ByCurrentCultureAndEntityGlobalIdsAsync(IEnumerable<Guid> globalIds, CancellationToken cancellationToken) {
		return (await localizedResourceCoreProvider.ByCurrentCultureAsyncAndEntityGlobalIds(globalIds, cancellationToken)).Select(LocalizedResourceProtectedPortable.Create);
	}

	async Task<IEnumerable<LocalizedResourceProtectedPortable>> ILocalizedResourceProtectedContract.ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture, CancellationToken cancellationToken) {
		return (await localizedResourceCoreProvider.ByEntityGlobalIdAndCultureAsync(entityGlobalId, culture, cancellationToken)).Select(LocalizedResourceProtectedPortable.Create);
	}

	async Task<IEnumerable<LocalizedResourceProtectedPortable>> ILocalizedResourceProtectedContract.ByEntityGlobalIdAsync(Guid entityGlobalId, CancellationToken cancellationToken) {
		return (await localizedResourceCoreProvider.ByEntityGlobalIdAsync(entityGlobalId, cancellationToken)).Select(LocalizedResourceProtectedPortable.Create);
	}
}