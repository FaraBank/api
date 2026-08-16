using No1.Commons.Exceptions;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Shared;
using System.Security.Claims;

namespace No1.FaraBank.Api.Services.Security;

public class LoggedInUserService(IHttpContextAccessor httpContextAccessor) : ILoggedInUserContract
{
	private LoggedInUser? loggedInUser;

	public static LoggedInUser ExtractUser(ClaimsPrincipal user) {
		Guid id = Guid.Parse(NullExpressionException.Exec(() => user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value));
		string? email = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;
		string? name = user.FindFirst("name")?.Value;
		string[] roles = user.Claims.Where(x => x.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role").Select(x => x.Value).ToArray();
		return new LoggedInUser(id, name, email, null, roles);
	}

	LoggedInUser? ILoggedInUserContract.GetLoggedInUser() {
		if (loggedInUser.HasValue()) {
			return loggedInUser;
		}

		ClaimsPrincipal? user = httpContextAccessor.HttpContext?.User;
		if (user == null) {
			return null;
		}

		bool isAuthenticated = user.Identity?.IsAuthenticated ?? false;
		if (!isAuthenticated) {
			return null;
		}

		loggedInUser = ExtractUser(user);
		return loggedInUser;
	}
}