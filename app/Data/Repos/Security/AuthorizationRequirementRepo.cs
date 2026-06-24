using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models.Security;

namespace No1.FaraBank.Api.Data.Repos.Security;

public class AuthorizationRequirementRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<AuthorizationRequirementEntity>(session, clock)
{
	internal async Task<AuthorizationRequirementEntity?> GetByNameAsync(string name, CancellationToken cancellationToken = default) {
		return await session.Query<AuthorizationRequirementEntity>().Where(x => x.Name == name).FirstOrDefaultAsync(cancellationToken);
	}
}