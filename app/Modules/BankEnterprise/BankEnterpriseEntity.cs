using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseEntity : EntityBase
{
	public virtual string Name { get; set; } = string.Empty;

	public virtual string BIC { get; set; } = string.Empty;

	public virtual FileEntity? Logo { get; set; }

	public virtual int OrderIndex { get; set; }
}