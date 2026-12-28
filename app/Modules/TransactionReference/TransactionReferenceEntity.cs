using NHibernate.Envers.Configuration.Attributes;
using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules.Transaction;

namespace No1.FaraBank.Api.Modules.TransactionReference;

[Audited]
public class TransactionReferenceEntity : EntityBase
{
	public virtual TransactionEntity Transaction { get; set; } = null!;

	[TextLength(Length = FieldLengths.TransactionReferenceLabel)]
	public virtual string Label { get; set; } = string.Empty;

	[TextLength(Length = FieldLengths.TransactionReferenceReference)]
	public virtual string Reference { get; set; } = string.Empty;
}