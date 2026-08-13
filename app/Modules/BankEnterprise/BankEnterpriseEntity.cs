using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterpriseEntity : EntityBase
{
	public virtual string Name { get; set; } = string.Empty;

	public virtual string BIC { get; set; } = string.Empty;

	public virtual FileEntity? Logo { get; set; }
}