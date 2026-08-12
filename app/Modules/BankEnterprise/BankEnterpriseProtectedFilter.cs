using No1.FaraBank.Api.Data.Query;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseProtectedFilter : EntityFilterBase
{
	public virtual TextFilter? Name { get; set; }

	public virtual TextFilter? BIC { get; set; }

	public virtual ComparableFilter<Guid>? Logo { get; set; }
}