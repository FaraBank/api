using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

[Audited]
public class TransactionEntity : EntityBase, IOwnedEntity
{
	public virtual FileEntity? Picture { get; set; }

	public virtual Guid OwnerGlobalID { get; init; }

	public virtual decimal AmountAbs { get; init; }

	public virtual decimal AmountSigned { get; init; }

	public virtual decimal OriginalAmount { get; init; }

	[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
	public virtual CurrencyEntity OriginalCurrency { get; init; } = null!;

	[Audited(TargetAuditMode = RelationTargetAuditMode.NotAudited)]
	public virtual BankAccountEntity? BankAccount { get; init; }

	public virtual Instant Initialized { get; init; }

	public virtual Instant? Finished { get; init; }

	[TextLength(Length = FieldLengths.TransactionStatus)]
	public virtual TransactionStatus Status { get; init; }

	[TextLength(Length = FieldLengths.TransactionSource)]
	public virtual TransactionSource Source { get; init; }

	[TextLength(Length = FieldLengths.TransactionComment)]
	public virtual string? Comment { get; init; }

	public virtual decimal? RemainedSigned { get; init; }

	public virtual IList<TransactionReferenceEntity> References { get; init; } = [];
}