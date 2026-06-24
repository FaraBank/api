namespace No1.FaraBank.Api.Config;

public class SecurityMappingConfig
{
	public List<SecurityRequirementEntry> SecurityRequirements { get; set; } = [];

	public Dictionary<string, Dictionary<string, List<string>>> RolePermissionsRequirements { get; set; } = [];

	internal bool IsEmpty() => this.SecurityRequirements.IsUseless() && this.RolePermissionsRequirements.IsUseless();
}