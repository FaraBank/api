using No1.Commons;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Security;

namespace No1.FaraBank.Api.Services.Security;

public class AuthorizationCache(IServiceProvider serviceProvider) : IAuthorizationCache
{
	private readonly ResettableLazy<Task<Dictionary<Permissions, string[]>>> lazyPermissionsRoles = new(() => serviceProvider.GetRequiredService<IAuthorizationRolePermissionContract>()!.PermissionsRolesAsync());

	void IAuthorizationCache.ClearCache() {
		this.lazyPermissionsRoles.Reset();
	}

	async Task<string[]?> IAuthorizationCache.GetRolesAsync(Permissions permission) {
		if ((await this.lazyPermissionsRoles.Value).TryGetValue(permission, out var roles)) {
			return roles;
		} else {
			return null;
		}
	}
}