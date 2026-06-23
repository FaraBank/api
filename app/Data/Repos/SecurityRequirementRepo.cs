using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Data.Repos;

internal class SecurityRequirementRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<SecurityRequirementEntity>(session, clock)
{
}