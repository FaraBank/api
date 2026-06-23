using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Services.Security;

public class RolePermissionService : IRolePermissionContract
{
	Task<Dictionary<string, string[]>> IRolePermissionContract.PermissionsRolesAsync() {
		throw new NotImplementedException();
	}
}