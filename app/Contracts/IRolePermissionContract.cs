using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts;

public interface IRolePermissionContract : IAutoRegisterContractService
{
	Task<Dictionary<string, string[]>> PermissionsRolesAsync();
}