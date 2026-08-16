using NHibernate.Linq;
using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.ClientVersion;

public class ClientVersionService(ISession session) : ModelServiceBase<ClientVersionEntity>(session), IClientVersionContract
{
	async Task<IEnumerable<ClientVersionEntity>> IClientVersionContract.AllAsync(CancellationToken cancellationToken) {
		return await session.Query<ClientVersionEntity>().ToListAsync(cancellationToken);
	}
}