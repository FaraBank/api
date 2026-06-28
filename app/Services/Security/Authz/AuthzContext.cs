namespace No1.FaraBank.Api.Services.Security.Authz;

public class AuthzContext
{
	public string UserId { get; set; } = default!;

	public string Resource { get; set; } = default!;

	public string Action { get; set; } = default!;

	public IDictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();
}