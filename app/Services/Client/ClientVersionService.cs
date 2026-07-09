using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Models.Client;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Client;

public class ClientVersionService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<ClientVersionEntity>(session, clock), IClientVersionContract
{
	async Task<IEnumerable<ClientVersionEntity>> IClientVersionContract.AllAsync(CancellationToken cancellationToken) {
		return await session.Query<ClientVersionEntity>().Where(x => x.Deleted == null).ToListAsync(cancellationToken);
	}
}