using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Models.Security;

public class AuthorizationExpressionEntity : EntityBase
{
	public virtual string Experssion { get; set; } = string.Empty;
}