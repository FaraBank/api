using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Security;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Services.Core;
using System.Configuration;

namespace No1.FaraBank.Api.Services.Security.Persistence;

public class AuthorizationPermissionService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<AuthorizationPermissionEntity>(session, clock), IAuthorizationPermissionContract
{
	async Task<AuthorizationPermissionEntity> IAuthorizationPermissionContract.EnsureCreatedAsync(string name, CancellationToken cancellationToken) {
		if (name.IsUseless()) {
			throw new ConfigurationErrorsException("Permission's key is null or empty.");
		}

		var current = await session.Query<AuthorizationPermissionEntity>().Where(x => x.Name == name && x.Deleted == null).FirstOrDefaultAsync(cancellationToken);
		if (current != null) {
			return current;
		}

		current = new AuthorizationPermissionEntity { Name = name };
		await session.SaveOrUpdateAsync(current, cancellationToken);

		return current;
	}
}