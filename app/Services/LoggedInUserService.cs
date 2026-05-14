using No1.FaraBank.Api.Commons;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Global;
using System.Security.Claims;

namespace No1.FaraBank.Api.Services;

public class LoggedInUserService(IHttpContextAccessor httpContextAccessor) : ILoggedInUserContract
{
	private LoggedInUser? loggedInUser;

	LoggedInUser? ILoggedInUserContract.GetLoggedInUser()
	{
		var user = httpContextAccessor.HttpContext?.User;
		if (user == null)
		{
			return null;
		}

		var isAuthenticated = user.Identity?.IsAuthenticated ?? false;
		if (!isAuthenticated)
		{
			return null;
		}

		if (this.loggedInUser.HasValue())
		{
			return this.loggedInUser;
		}

		var id = Guid.Parse((user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value) ?? throw new UnexptedNullException());
		this.loggedInUser = new LoggedInUser(id, "NAME", "EMAIL", "PHONE");

		return this.loggedInUser;
	}
}