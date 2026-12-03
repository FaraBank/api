using No1.FaraBank.Api.Autofac;
using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public interface ILocalizedResourceProtectedContract : IContract
{
	Task<LocalizedResourceProtectedPortable?> ByEntityGlobalIdAndKeyAndCurrentCultureAsync(Guid entityGlobalId, string key, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAsync(Guid entityGlobalId, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture, CancellationToken cancellationToken = default);

	Task<IEnumerable<LocalizedResourceProtectedPortable>> ByCurrentCultureAndEntityGlobalIdsAsync(IEnumerable<Guid> globalIds, CancellationToken cancellationToken = default);
}