using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Repos;

public class BankAccountRepo(NHibernate.ISession session)
{
    public IList<BankAccountEntity> Paged(Pagination<BankAccountEntity> pagination)
    {
        return [.. session
                .Query<BankAccountEntity>()
                .OrderBy(x => x.ID)
                .Skip(pagination.StartRowIndex)
                .Take(pagination.Size)]
            ;
    }

    public BankAccountEntity Persist(BankAccountEntity bankAccount)
    {
        session.SaveOrUpdate(bankAccount);
        return bankAccount;
    }
}