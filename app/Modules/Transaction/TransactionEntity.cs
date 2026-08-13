using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using No1.FaraBank.Api.Modules.File;

namespace No1.FaraBank.Api.Modules.Transaction;

public class TransactionEntity : EntityBase, IOwnedEntity
{
	public virtual Guid OwnerGlobalID { get; set; }

	public virtual FileEntity? Picture { get; set; }
}