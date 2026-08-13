using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public class ClientVersionService(NHibernate.ISession session) : ModelServiceBase<ClientVersionEntity>(session), IClientVersionContract
{
	async Task<IEnumerable<ClientVersionEntity>> IClientVersionContract.AllAsync(CancellationToken cancellationToken) {
		return await session.Query<ClientVersionEntity>().ToListAsync(cancellationToken);
	}
}