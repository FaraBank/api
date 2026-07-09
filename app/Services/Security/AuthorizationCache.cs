using No1.Commons;
using No1.FaraBank.Api.Contracts.Security;

namespace No1.FaraBank.Api.Services.Security;

public class AuthorizationCache(IServiceProvider serviceProvider) : IAuthorizationCache
{
	private readonly ResettableLazy<Task<Dictionary<string, string[]>>> lazyPermissionsRoles = new(() => serviceProvider.GetRequiredService<IAuthorizationRolePermissionContract>()!.PermissionsRolesAsync());

	void IAuthorizationCache.ClearCache() {
		this.lazyPermissionsRoles.Reset();
	}

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "_")]
	async Task<string[]?> IAuthorizationCache.GetRolesAsync(string permission) {
		var debug = await this.lazyPermissionsRoles.Value;
		if ((await this.lazyPermissionsRoles.Value).TryGetValue(permission, out var roles)) {
			return roles;
		} else {
			return null;
		}
	}
}