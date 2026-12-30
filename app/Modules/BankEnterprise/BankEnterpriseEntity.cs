using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseEntity : EntityBase
{
	[TextLength(Length = FieldLengths.BankEnterpriseName)]
	public virtual string Name { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.BankEnterpriseBIC)]
	public virtual string BIC { get; set; } = string.Empty;

	public virtual FileEntity? Logo { get; set; }

	public virtual int OrderIndex { get; set; }
}