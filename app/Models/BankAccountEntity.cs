using No1.FaraBank.Api.Commons.Enums;
using NodaTime;

namespace No1.FaraBank.Api.Models;

public class BankAccountEntity
{
    public virtual long ID { get; set; }

    public virtual Guid GlobalID { get; set; } = Guid.NewGuid();

    public virtual bool SyncForced { get; set; } = false;

    public virtual Instant Created { get; set; }

    public virtual Instant Updated { get; set; }

    public virtual Instant? Deleted { get; set; }

    public virtual Currency Currency { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual decimal BalanceSigned { get; set; } = 0;

    public virtual decimal BalanceAbsolute { get; set; } = 0;

    public virtual string Number { get; set; } = string.Empty;

    public virtual string IBAN { get; set; } = string.Empty;

    public virtual string CustomerID { get; set; } = string.Empty;

    public virtual string Comment { get; set; } = string.Empty;

    public virtual Instant? BalanceLastUpdate { get; set; }

    public virtual string BankName { get; set; } = string.Empty;

    public virtual string BIC { get; set; } = string.Empty;
}