namespace No1.FaraBank.Api.Config;

public class SecurityMappingConfig
{
	public Dictionary<string, List<string>> RolePermissions { get; set; } = [];

	public List<(string Name, Type Type, string Data)> Requirements { get; set; } = [];

	internal bool IsEmpty() {
		return this.RolePermissions.IsUseless() || this.Requirements.IsUseless();
	}
}