using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Repos.Core;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Data.Repos;

internal class RolePermissionRepo(NHibernate.ISession session, IClockContract clock) : RepoBase<RolePermissionEntity>(session, clock)
{
}