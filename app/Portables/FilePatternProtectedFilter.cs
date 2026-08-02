using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public class FilePatternProtectedFilter : EntityFilterBase
{
	public virtual EntityFilter<FilePatternEntity>? Parent { get; set; }

	public virtual TextFilter? Key { get; set; }

	public virtual TypeFilter? Type { get; set; }
}