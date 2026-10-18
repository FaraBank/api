using No1.FaraBank.Api.Contracts;
using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public interface ILocalizedResourceCoreContract : IModelServiceContract<LocalizedResourceEntity>
{
	Task<LocalizedResourceEntity?> ByEntityGlobalIdAndKeyAndCurrentCultureAsync(Guid entityGlobalId, string key, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceEntity>> ByEntityGlobalIdAsync(Guid entityGlobalId, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceEntity>> ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceEntity>> ByCurrentCultureAsyncAndEntityGlobalIds(IEnumerable<Guid> globalIds, CancellationToken cancellationToken = default);
}