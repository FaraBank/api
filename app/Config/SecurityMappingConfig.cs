using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public class SecurityMappingConfig : IConfig
{
	public Dictionary<string, List<string>> PermissionsRoleRequirements { get; set; } = [];

	internal bool IsEmpty() => this.PermissionsRoleRequirements.IsUseless();
}