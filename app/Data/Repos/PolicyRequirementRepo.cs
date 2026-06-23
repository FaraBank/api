using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Data.Repos;

public class PolicyRequirementRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<PolicyRequirementEntity>(session, clock)
{
	public async Task<IEnumerable<PolicyRequirementEntity>> FilterByPolicyNameAsync(string policyName, CancellationToken cancellationToken = default) {
		return await session.Query<PolicyRequirementEntity>().Where(x => x.Policy == policyName).ToListAsync(cancellationToken);
	}
}