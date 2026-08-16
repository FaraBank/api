using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.Transaction;

[Audited]
public class TransactionEntity : EntityBase, IOwnedEntity
{
	public virtual FileEntity? Picture { get; set; }

	public virtual Guid OwnerGlobalID { get; init; }
}