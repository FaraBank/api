using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public interface IClientVersionContract : IModelServiceContract<ClientVersionEntity>
{
	Task<IEnumerable<ClientVersionEntity>> AllAsync(CancellationToken cancellationToken = default);
}