using System.Globalization;

namespace No1.FaraBank.Api.Modules.LocalizedResource;

public interface ILocalizedResourceContract
{
	Task<List<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAsync(Guid entityGlobalId);

	Task<List<LocalizedResourceProtectedPortable>> ByEntityGlobalIdAndCultureAsync(Guid entityGlobalId, CultureInfo culture);
}