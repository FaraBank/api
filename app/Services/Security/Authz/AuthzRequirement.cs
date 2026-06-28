namespace No1.FaraBank.Api.Services.Security.Authz;

public abstract class AuthzRequirement
{
	public string Name { get; }

	protected AuthzRequirement(string name) {
		this.Name = name;
	}
}