using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Security;

public class UserRoleEntity : EntityBase
{
	public Guid UserID { get; set; }

	public RoleEntity? Role { get; set; }
}