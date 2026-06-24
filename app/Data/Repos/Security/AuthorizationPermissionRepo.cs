using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos.Security;

public class AuthorizationPermissionRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationPermissionEntity>(session, clock)
{
	internal async Task<AuthorizationPermissionEntity> GetByNameAsync(string name, CancellationToken cancellationToken) {
		return await session.Query<AuthorizationPermissionEntity>().Where(x => x.Name == name).FirstOrDefaultAsync(cancellationToken);
	}
}