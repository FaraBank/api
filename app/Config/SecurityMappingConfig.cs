namespace No1.FaraBank.Api.Config;

public class SecurityMappingConfig
{
	public Dictionary<string, List<string>> PermissionsRoleRequirements { get; set; } = [];

	internal bool IsEmpty() => this.PermissionsRoleRequirements.IsUseless();
}