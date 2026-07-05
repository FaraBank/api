using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Services.Core;
using System.Configuration;

namespace No1.FaraBank.Api.Services.Security.Persistence;

public class AuthorizationRoleService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<AuthorizationRoleEntity>(session, clock), IAuthorizationRoleContract
{
	async Task<AuthorizationRoleEntity> IAuthorizationRoleContract.EnsureCreatedAsync(string name, CancellationToken cancellationToken) {
		if (name.IsUseless()) {
			throw new ConfigurationErrorsException("Role's name is null or empty.");
		}

		var current = await session.Query<AuthorizationRoleEntity>().Where(x => x.Deleted == null && x.Name == name).FirstOrDefaultAsync(cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationRoleEntity { Name = name };
		await session.SaveOrUpdateAsync(current, cancellationToken);

		return current;
	}
}