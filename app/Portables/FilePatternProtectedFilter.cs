using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public class FilePatternProtectedFilter : EntityFilterBase
{
	public EntityFilter<FilePatternEntity>? ID2 { get; set; }
}