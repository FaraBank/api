namespace No1.FaraBank.Api.Modules.BankEnterprise;

public class BankEnterprisePublicService(IBankEnterpriseCoreContract bankEnterpriseProvider) : IBankEnterprisePublicContract
{
	Task<IEnumerable<BankEnterprisePublicPortable>> IBankEnterprisePublicContract.ListAsync(CancellationToken cancellationToken) {
		return bankEnterpriseProvider.AllAsync(BankEnterprisePublicPortable.Create, cancellationToken);
	}
}