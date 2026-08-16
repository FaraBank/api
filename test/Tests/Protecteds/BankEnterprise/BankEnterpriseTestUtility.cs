using NHibernate;
using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;

namespace test.Tests.Protecteds.BankEnterprise;

internal static class BankEnterpriseTestUtility
{
	public static async Task<BankEnterpriseEntity> EnsureBankEnterpriseAsync(
		ISession session,
		string name = "Bank",
		string bic = "Enterprise"
	) {
		BankEnterpriseEntity? entity = await session.Query<BankEnterpriseEntity>().Where(x => x.Name == name && x.BIC == bic).FirstOrDefaultAsync();
		if (entity == null) {
			entity = new BankEnterpriseEntity { Name = name, BIC = bic, };
			await session.SaveOrUpdateAsync(entity);
		}

		return entity;
	}
}