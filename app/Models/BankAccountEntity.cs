using No1.FaraBank.Api.Commons.Enums;
using NodaTime;

namespace No1.FaraBank.Api.Models;

/// <summary>
/// 
/// </summary>
public class BankAccountEntity
{
    /// <summary>
    /// 
    /// </summary>
    public virtual long ID { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual Guid GlobalID { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 
    /// </summary>
    public virtual bool SyncForced { get; set; } = false;

    /// <summary>
    /// 
    /// </summary>
    public virtual Instant Created { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual Instant Updated { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual Instant? Deleted { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual Currency Currency { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual string Name { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual decimal BalanceSigned { get; set; } = 0;

    /// <summary>
    /// 
    /// </summary>
    public virtual decimal BalanceAbsolute { get; set; } = 0;

    /// <summary>
    /// 
    /// </summary>
    public virtual string Number { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual string IBAN { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual string CustomerID { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual string Comment { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual Instant? BalanceLastUpdate { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public virtual string BankName { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public virtual string BIC { get; set; } = string.Empty;
}

