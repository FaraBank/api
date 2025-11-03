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

    public Guid GlobalID { get; set; }

    public bool SyncForced { get; set; }

    public Instant Created { get; set; }

    public Instant Updated { get; set; }
    public Instant? Deleted { get; set; }
    public Currency Currency { get; set; }
    public String Name { get; set; }
    public decimal BalanceSigned { get; set; }
    public decimal BalanceAbsolute { get; set; }
    public String Number { get; set; }
    public String IBAN { get; set; }
    public String CustomerID { get; set; }
    public String Comment { get; set; }
    public Instant BalanceLastUpdate { get; set; }
    public String? BankName { get; set; }
    public String? BIC { get; set; }
}

