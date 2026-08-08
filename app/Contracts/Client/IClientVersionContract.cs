using No1.FaraBank.Api.Models.Client;

namespace No1.FaraBank.Api.Contracts.Client;

public interface IClientVersionContract : IModelServiceContract<ClientVersionEntity>
{
	Task<IEnumerable<ClientVersionEntity>> AllAsync(CancellationToken cancellationToken = default);
}