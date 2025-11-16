using FluentNHibernate.Data;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Repos;

/// <summary>
/// 
/// </summary>
public class BankAccountRepo(NHibernate.ISession session)
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pagination"></param>
    /// <returns></returns>
    public IList<BankAccountEntity> Paged(Pagination<BankAccountEntity> pagination)
    {
        return [.. session
                .Query<BankAccountEntity>()
                .OrderBy(x => x.ID)
                .Skip(pagination.StartRowIndex)
                .Take(pagination.Size)]
            ;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bankAccount"></param>
    /// <returns></returns>
    public BankAccountEntity Persist(BankAccountEntity bankAccount)
    {
        session.SaveOrUpdate(bankAccount);
        return bankAccount;
    }
}