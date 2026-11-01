using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;
using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceCoreService(Nession session) : ModelServiceBase<LocalizedResourceEntity>(session), ILocalizedResourceCoreContract
{
	async Task<LocalizedResourceEntity?> ILocalizedResourceCoreContract.ByEntityGlobalIdAndKeyAndCurrentCultureAsync(Guid entityGlobalId, string key, CancellationToken cancellationToken) {
		return await session.Query<LocalizedResourceEntity>().Where(x => x.EntityGlobalID == entityGlobalId && x.Key == key && x.Culture == CultureInfo.CurrentCulture).SingleOrDefaultAsync(cancellationToken);
	}

	async Task<IEnumerable<LocalizedResourceEntity>> ILocalizedResourceCoreContract.ByEntityGlobalIdAsync(Guid entityGlobalId, CancellationToken cancellationToken) {
		return await session.Query<LocalizedResourceEntity>().Where(x => x.EntityGlobalID == entityGlobalId).ToListAsync(cancellationToken);
	}

	async Task<IEnumerable<LocalizedResourceEntity>> ILocalizedResourceCoreContract.ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture, CancellationToken cancellationToken) {
		return await session.Query<LocalizedResourceEntity>().Where(x => x.EntityGlobalID == entityGlobalId && x.Culture == culture).ToListAsync(cancellationToken);
	}

	async Task<IEnumerable<LocalizedResourceEntity>> ILocalizedResourceCoreContract.ByCurrentCultureAsyncAndEntityGlobalIds(IEnumerable<Guid> globalIds, CancellationToken cancellationToken) {
		return await session.Query<LocalizedResourceEntity>().Where(x => globalIds.Contains(x.EntityGlobalID) && x.Culture == CultureInfo.CurrentUICulture).ToListAsync(cancellationToken);
	}
}