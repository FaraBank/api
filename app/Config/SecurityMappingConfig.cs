namespace No1.FaraBank.Api.Config;

public class SecurityMappingConfig
{
	public List<AuthorizationRequirementEntry> Requirements { get; set; } = [];

	public Dictionary<string, Dictionary<string, List<string>>> PermissionsRoleRequirements { get; set; } = [];

	internal bool IsEmpty() => this.Requirements.IsUseless() && this.PermissionsRoleRequirements.IsUseless();
}