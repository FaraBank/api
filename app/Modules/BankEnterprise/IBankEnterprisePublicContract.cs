using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public interface IBankEnterprisePublicContract : IContract
{
	Task<IEnumerable<BankEnterprisePublicPortable>> ListAsync(CancellationToken cancellationToken = default);
}