using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts;

public interface IModelServiceContract : IAutoRegisterContractService
{
	Task<bool> AnyAsync(CancellationToken cancellationToken = default);
}