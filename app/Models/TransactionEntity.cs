using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models;

public class TransactionEntity : EntityBase, IOwnedEntity
{
	public virtual Guid OwnerGlobalID { get; set; }

	public virtual FileEntity Picture { get; set; } = null!;
}