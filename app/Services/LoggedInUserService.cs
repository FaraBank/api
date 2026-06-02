using System.Security.Claims;
using No1.Commons.Exceptions;
using No1.Commons.Extensions;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Shared;

namespace No1.FaraBank.Api.Services;

public class LoggedInUserService(IHttpContextAccessor httpContextAccessor) : ILoggedInUserContract
{
    private LoggedInUser? loggedInUser;

    LoggedInUser? ILoggedInUserContract.GetLoggedInUser()
    {
        if (this.loggedInUser.HasValue())
        {
            return this.loggedInUser;
        }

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

        var id = Guid.Parse(NullExpressionException.Exec(() => (user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        this.loggedInUser = new LoggedInUser(id, "NAME", "EMAIL", "PHONE");

        return this.loggedInUser;
    }
}