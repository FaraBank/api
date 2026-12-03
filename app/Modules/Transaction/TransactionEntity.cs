using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.File;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

[Audited]
public class TransactionEntity : EntityBase, IOwnedEntity
{
	public virtual FileEntity? Picture { get; set; }

	public virtual Guid OwnerGlobalID { get; init; }

	public virtual decimal AmountAbs { get; init; }

	public virtual decimal AmountSigned { get; init; }

	public virtual BankAccountEntity? BankAccount { get; init; }

	public virtual Instant Initialized { get; init; }

	public virtual Instant? Finished { get; init; }

	public virtual TransactionStatus Status { get; init; }

	public virtual TransactionSource Source { get; init; }

	public virtual string? Reference1 { get; init; }

	public virtual string? Reference2 { get; init; }

	public virtual string? Reference3 { get; init; }

	public virtual string? Reference4 { get; init; }

	public virtual string? Reference5 { get; init; }

	public virtual string? Comment { get; init; }

	public virtual decimal RemainedSigned { get; init; }
}