using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;
using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public class LocalizedResourceService(NHSession session) : ModelServiceBase<LocalizedResourceEntity>(session), ILocalizedResourceContract
{
	public async Task<List<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAsync(Guid entityGlobalId) {
		return [
			.. (await session
				.Query<LocalizedResourceEntity>()
				.Where(x => x.EntityGlobalID.Equals(entityGlobalId))
				.ToListAsync())
			.Select(LocalizedResourceProtectedPortable.Create),
		];
	}

	public async Task<List<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture) {
		return [
			.. (await session
				.Query<LocalizedResourceEntity>()
				.Where(x => x.EntityGlobalID.Equals(entityGlobalId) && x.Culture.Equals(culture))
				.ToListAsync())
			.Select(LocalizedResourceProtectedPortable.Create),
		];
	}
}