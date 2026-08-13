using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public interface IBankEnterprisePublicContract : IContract
{
	Task<IEnumerable<BankEnterprisePublicPortable>> ListAsync(CancellationToken cancellationToken = default);
}